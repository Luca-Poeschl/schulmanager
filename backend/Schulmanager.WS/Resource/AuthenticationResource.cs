using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Schulmanager.Core.db;
using Schulmanager.Core.Entities;
using Schulmanager.Core.Models;
using Schulmanager.WS.Methods;
using Schulmanager.WS.Services;

namespace Schulmanager.WS.Resource;

public static class AuthenticationResource
{
    public static async Task Middleware(HttpContext context, RequestDelegate next)
    {
        var accessToken = AuthenticationMethods.VerifyToken(context.Request.Cookies["access_token"]);
        var refreshToken = AuthenticationMethods.VerifyToken(context.Request.Cookies["refresh_token"]);

        if (accessToken == null)
        {
            if (refreshToken != null)
            {
                var factory = context.RequestServices.GetRequiredService<IDbContextFactory<SchulmanagerDbContext>>();
                await using var db = await factory.CreateDbContextAsync();
                
                // query db to see if the refresh token is valid
                var query = await db.Token.Where(i =>
                        i.UserId == refreshToken.UserId && i.Value == context.Request.Cookies["refresh_token"])
                    .ToListAsync();

                if (query.Count < 1)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsJsonAsync(new { error = "Invalid token" });
                    return;
                }

                var (accessTokenValue, accessTokenExpirationTimestamp) = AuthenticationMethods.GenerateToken(refreshToken,
                    DateTime.Now.AddMinutes(AuthenticationMethods._AccessTimeout));

                context.Response.Cookies.Append("access_token", accessTokenValue, new CookieOptions()
                {
                    Expires = DateTimeOffset.FromUnixTimeSeconds(accessTokenExpirationTimestamp),
                    HttpOnly = true,
                    IsEssential = true,
                });

                context.Response.Cookies.Append("user_info", JsonSerializer.Serialize(refreshToken), new CookieOptions()
                {
                    Expires = DateTimeOffset.FromUnixTimeSeconds(accessTokenExpirationTimestamp),
                    IsEssential = true,
                });

                context.Items["User"] = refreshToken;
                await next(context);
                return;
            }

            context.Response.Cookies.Append("refresh_token", "", new CookieOptions()
            {
                Expires = DateTimeOffset.Now,
                HttpOnly = true,
                IsEssential = true,
            });
            
            context.Response.Cookies.Append("access_token", "", new CookieOptions()
            {
                Expires = DateTimeOffset.Now,
                HttpOnly = true,
                IsEssential = true,
            });
            
            context.Response.Cookies.Append("user_info", "", new CookieOptions()
            {
                Expires = DateTimeOffset.Now,
                HttpOnly = true,
                IsEssential = true,
            });

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Invalid token" });
            return;
        }

        context.Items["User"] = refreshToken;
        await next(context);
    }
    
    public static IResult FetchUser([FromServices] IDbContextFactory<SchulmanagerDbContext> factory,
        HttpContext context)
    {
        return Results.Ok();
    }

    public static async Task<IResult> Auth([FromServices] IDbContextFactory<SchulmanagerDbContext> factory, HttpContext context, LoginDto data)
    {
        try
        {
            await using var db = await factory.CreateDbContextAsync();

            Console.WriteLine("Authenticating user");
            User? user = await AuthenticationMethods.LDAPAuthenticate(db, data);

            if (user == null)
                return Results.Unauthorized();

            var teacherObject = await AuthenticationMethods.GetTeacherFromUser(db, user);

            var studentObject = await AuthenticationMethods.GetStudentFromUser(db, user);

            var userObject = new UserInfoDto(user.UserId, user.Username, teacherObject?.Abbreviation,
                studentObject?.Class.Name, user.Role);

            var (refreshTokenValue, refreshTokenExpirationTimestamp) =
                AuthenticationMethods.GenerateToken(userObject, DateTime.Now.AddDays(AuthenticationMethods._RefreshTimeout));

            DateTime refreshTokenExpirationDate = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc)
                .AddSeconds(refreshTokenExpirationTimestamp);

            Token refreshToken = new Token()
            {
                ExpirationDate = refreshTokenExpirationDate,
                UserId = user.UserId,
                Value = refreshTokenValue
            };

            await db.AddAsync(refreshToken);
            int count = await db.SaveChangesAsync();

            if (count < 1)
                return Results.InternalServerError();

            var (accessTokenValue, accessTokenExpirationTimestamp) =
                AuthenticationMethods.GenerateToken(userObject, DateTime.Now.AddMinutes(AuthenticationMethods._AccessTimeout));

            context.Response.Cookies.Append("refresh_token", refreshTokenValue, new CookieOptions()
            {
                Expires = DateTimeOffset.FromUnixTimeSeconds(refreshTokenExpirationTimestamp),
                HttpOnly = true,
                IsEssential = true,
            });

            context.Response.Cookies.Append("access_token", accessTokenValue, new CookieOptions()
            {
                Expires = DateTimeOffset.FromUnixTimeSeconds(accessTokenExpirationTimestamp),
                HttpOnly = true,
                IsEssential = true,
            });

            context.Response.Cookies.Append("user_info", JsonSerializer.Serialize(userObject), new CookieOptions()
            {
                Expires = DateTimeOffset.FromUnixTimeSeconds(accessTokenExpirationTimestamp),
                IsEssential = true,
            });

            return Results.Ok();
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    public static async Task<IResult> SignOut([FromServices] IDbContextFactory<SchulmanagerDbContext> factory,
        HttpContext context)
    {
        try
        {
            if (!(context.Items["User"] is UserInfoDto userObject))
            {
                return Results.Unauthorized();
            }

            await using var db = await factory.CreateDbContextAsync();

            var token = context.Request.Cookies["refresh_token"];

            var query = await db.Token
                .AsNoTracking()
                .Where(i => i.Value == token && i.UserId == userObject.UserId)
                .ToListAsync();

            if (query.Count < 1)
            {
                return Results.NotFound();
            }

            context.Response.Cookies.Append("refresh_token", "", new CookieOptions()
            {
                Expires = DateTimeOffset.Now,
                HttpOnly = true,
                IsEssential = true,
            });

            context.Response.Cookies.Append("access_token", "", new CookieOptions()
            {
                Expires = DateTimeOffset.Now,
                HttpOnly = true,
                IsEssential = true,
            });

            context.Response.Cookies.Append("user_info", "", new CookieOptions()
            {
                Expires = DateTimeOffset.Now,
                IsEssential = true,
            });

            db.Remove(query.First());
            var count = await db.SaveChangesAsync();

            if (count < 1)
            {
                return Results.InternalServerError();
            }

            return Results.Ok();
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }
}