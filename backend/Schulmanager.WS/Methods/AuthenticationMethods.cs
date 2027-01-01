using System.DirectoryServices.Protocols;
using System.Net;
using System.Text;
using System.Text.Json;
using Jose;
using Microsoft.EntityFrameworkCore;
using Schulmanager.Core.db;
using Schulmanager.Core.Entities;
using Schulmanager.Core.Models;

namespace Schulmanager.WS.Methods;

public static class AuthenticationMethods
{
    private static byte[] _JWTKey = Encoding.UTF8.GetBytes(DotNetEnv.Env.GetString("JWT_KEY"));

    private static Tuple<string, UserRole>[] _BaseDN =
    {
        new(DotNetEnv.Env.GetString("LDAP_STUDENT_PATH"), UserRole.Student),
        new(DotNetEnv.Env.GetString("LDAP_TEACHER_PATH"), UserRole.Teacher),
        new(DotNetEnv.Env.GetString("LDAP_ADMIN_PATH"), UserRole.Admin)
    };

    private static string _LDAPDomain = DotNetEnv.Env.GetString("LDAP_DOMAIN");
    private static int _LDAPPort = int.Parse(DotNetEnv.Env.GetString("LDAP_PORT"));
    private static string _LDAPLogin = DotNetEnv.Env.GetString("LDAP_LOGIN");
    private static string _LDAPPassword = DotNetEnv.Env.GetString("LDAP_PASSWORD");

    public static int _AccessTimeout = int.Parse(DotNetEnv.Env.GetString("AUTH_ACCESS_TOKEN_TIMEOUT_MINUTES"));
    public static int _RefreshTimeout = int.Parse(DotNetEnv.Env.GetString("AUTH_REFRESH_TOKEN_TIMEOUT_DAYS"));

    public static Tuple<string, long> GenerateToken(UserInfoDto user, DateTime expirationDate)
    {
        long timestamp = new DateTimeOffset(expirationDate).ToUnixTimeSeconds();

        var payload = new Dictionary<string, object>()
        {
            { "sub", JsonSerializer.Serialize(user) },
            { "exp", timestamp },
        };

        return new Tuple<string, long>(
            Jose.JWT.Encode(payload, _JWTKey, JwsAlgorithm.HS256),
            timestamp);
    }

    public static UserInfoDto? VerifyToken(string? token)
    {
        try
        {
            if (token == null)
                return null;

            var decoded = JWT.Decode<Dictionary<string, object>>(token, _JWTKey, JwsAlgorithm.HS256);

            if (decoded.ContainsKey("exp") && decoded["exp"] is long expTimestamp)
            {
                var expirationTime = DateTimeOffset.FromUnixTimeSeconds(expTimestamp).UtcDateTime;

                if (DateTime.UtcNow > expirationTime)
                {
                    return null;
                }
            }
            else
            {
                return null;
            }

            if (decoded.ContainsKey("sub") && JsonSerializer.Deserialize<UserInfoDto>(decoded["sub"].ToString()!) is
                    { } userObject)
                return userObject;

            return null;
        }
        catch (Exception e)
        {
            return null;
        }
    }

    public static async Task<User?> LDAPAuthenticate(SchulmanagerDbContext context, LoginDto data)
    {
        try
        {

            Console.WriteLine("Ldap connecting...");
            Console.WriteLine(data.Username);
            Console.WriteLine(data.Password);
            using var connection = new LdapConnection(new LdapDirectoryIdentifier(_LDAPDomain, _LDAPPort),
                new NetworkCredential(_LDAPLogin, _LDAPPassword), AuthType.Basic);
            connection.SessionOptions.ProtocolVersion = 3;
            connection.Bind(); // Bind successfully

            Console.WriteLine("Ldap connected, looking for user");
            var result = FindUserDnRecursive(data.Username, connection);

            if (result == null)
                return null;

            Console.WriteLine("Found user authenticating...");
            var (userDn, role) = result;
            connection.Bind(new NetworkCredential(userDn, data.Password)); // Bind successfully

            Console.WriteLine("Connected...");
            return await GetUser(context, data, userDn, role);
        }
        catch (LdapException e)
        {
            Console.WriteLine(e);
            return null;
        }
    }

    private static Tuple<string, UserRole>? FindUserDnRecursive(string username, LdapConnection connection)
    {
        foreach (var (baseDn, role) in _BaseDN)
        {
            try
            {
                var searchRequest = new SearchRequest(
                    baseDn,
                    $"(|(uid={username})(sAMAccountName={username})(cn={username}))",
                    SearchScope.Subtree, // This searches recursively through ALL subdirectories
                    new[] { "distinguishedName" }
                );

                var searchResponse = (SearchResponse)connection.SendRequest(searchRequest);

                if (searchResponse.Entries.Count > 0)
                {
                    return new(searchResponse.Entries[0].DistinguishedName, role);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching {baseDn}: {ex.Message}");
            }
        }

        return new(username, UserRole.Unknown);
    }

    public static async Task<Student?> GetStudentFromUser(SchulmanagerDbContext context, User user)
    {
        if (user.Role == UserRole.Teacher)
            return null;

        var query = await context.Student.Where(i => i.User.UserId == user.UserId).Include(i => i.Class).ToListAsync();

        return query.FirstOrDefault();
    }

    public static async Task<Teacher?> GetTeacherFromUser(SchulmanagerDbContext context, User user)
    {
        if (user.Role == UserRole.Student)
            return null;

        var query = await context.Teacher.Where(i => i.User.UserId == user.UserId).ToListAsync();

        return query.FirstOrDefault();
    }

    private static async Task<User?> GetUser(SchulmanagerDbContext context, LoginDto data, string userDn, UserRole role)
    {
        var dnParts = userDn.Split(',');
        string parentContainer = dnParts[1]; // "OU=Teachers", "CN=Users", etc.

        if (role == UserRole.Student)
        {
            var query = await context.Student.AsNoTracking().Where(i => i.User.Username == data.Username)
                .Include(i => i.User).ToListAsync();

            if (query.Count < 1)
            {
                string className = parentContainer.Substring(3).ToLower();
                var classList = await context.Class.AsNoTracking().Where(i => i.Name == className).ToListAsync();

                if (classList.Count < 1)
                    return null;

                Student student = new Student()
                {
                    User = new User()
                    {
                        FirstName = data.Username,
                        LastName = data.Username,
                        Role = role,
                        Username = data.Username
                    },
                    ClassId = classList.First().ClassId
                };

                await context.AddAsync(student);
                await context.SaveChangesAsync();
                context.Update(student);

                return student.User;
            }

            return query.First().User;
        }

        if (role == UserRole.Teacher)
        {
            var query = await context.Teacher.AsNoTracking().Where(i => i.User.Username == data.Username)
                .Include(i => i.User).ToListAsync();

            if (query.Count < 1)
            {
                Teacher teacher = new Teacher()
                {
                    User = new User()
                    {
                        FirstName = data.Username,
                        LastName = data.Username,
                        Role = role,
                        Username = data.Username
                    },
                    Abbreviation = data.Username
                };

                await context.AddAsync(teacher);
                await context.SaveChangesAsync();
                context.Update(teacher);

                return teacher.User;
            }

            return query.First().User;
        }

        if (role == UserRole.Admin)
        {
            var query = await context.Administrator.AsNoTracking().Where(i => i.User.Username == data.Username)
                .Include(i => i.User).ToListAsync();

            if (query.Count < 1)
            {
                Administrator admin = new Administrator()
                {
                    User = new User()
                    {
                        FirstName = data.Username,
                        LastName = data.Username,
                        Role = role,
                        Username = data.Username
                    },
                };

                await context.AddAsync(admin);
                await context.SaveChangesAsync();
                context.Update(admin);

                return admin.User;
            }

            return query.First().User;
        }

        var standardQuery = await context.User.AsNoTracking().Where(i => i.Username == data.Username).ToListAsync();

        if (standardQuery.Count < 1)
        {
            User user = new User()
            {
                FirstName = data.Username,
                LastName = data.Username,
                Role = role,
                Username = data.Username
            };

            await context.AddAsync(user);
            await context.SaveChangesAsync();
            context.Update(user);

            return user;
        }

        return standardQuery.First();
    }
}