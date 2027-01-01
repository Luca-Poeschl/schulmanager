using Microsoft.AspNetCore.Diagnostics;
using Microsoft.OpenApi.Models;
using Scalar.AspNetCore;
using Schulmanager.WS;
using Schulmanager.WS.Resource;

var builder = WebApplication.CreateBuilder(args);

// Add services from Startup.cs
var startup = new Startup();
startup.ConfigureServices(builder.Services);

// Nur im Dev
if (builder.Environment.IsDevelopment())
{
    // Sammelt Daten der Endpunkte
    builder.Services.AddEndpointsApiExplorer();
    // Generiert OpenAPI-Service inkl. Cookie-Auth für Scalar
    builder.Services.AddOpenApi(options =>
    {
        options.AddDocumentTransformer((document, _, _) =>
        {
            document.Components ??= new OpenApiComponents();
            document.Components.SecuritySchemes["cookieAuth"] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.ApiKey,
                In = ParameterLocation.Cookie,
                Name = "access_token",
                Description = "Login über POST /auth; danach wird das Cookie automatisch mitgeschickt."
            };

            var cookieSecurityRequirement = new OpenApiSecurityRequirement
            {
                [new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "cookieAuth"
                    }
                }] = Array.Empty<string>()
            };

            foreach (var pathItem in document.Paths)
            {
                if (pathItem.Key.Equals("/auth", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                foreach (var operation in pathItem.Value.Operations.Values)
                {
                    operation.Security ??= new List<OpenApiSecurityRequirement>();
                    operation.Security.Add(cookieSecurityRequirement);
                }
            }

            return Task.CompletedTask;
        });
    });

    // Registriert die CORS-Dienste
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
        {
            policy.WithOrigins("http://127.0.0.1:5500", "http://localhost:5500")
                .AllowAnyMethod() // Erlaubt GET, POST, PUT, DELETE, etc.
                .AllowCredentials()
                .AllowAnyHeader(); // Erlaubt alle HTTP-Header
        });
    });
}

var app = builder.Build();

app.UseExceptionHandler(exceptionHandlerApp =>
{
    exceptionHandlerApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

        if (exception is BadHttpRequestException)
        {
            context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
            await context.Response.WriteAsync(
                "Ungültigen Wert übergeben"
            );
        }
        else
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        }
    });
});

if (app.Environment.IsDevelopment())
{
    // Generiert das openapi.json unter /openapi/v1.json
    app.MapOpenApi();
    // Generiert die UI
    app.MapScalarApiReference();
    // Die custom-definierte CORS-Regel verwenden
    app.UseCors("AllowAll");
}

#region  AuthentificationResource

app.UseWhen(context => context.Request.Path.StartsWithSegments("/api"), appBuilder =>
{
    appBuilder.Use(MiscellaneousResource.Middleware);
    appBuilder.Use(AuthenticationResource.Middleware);
});

app.MapGet("/api/fetchUser", AuthenticationResource.FetchUser)
    .WithSummary("Token aktualisieren")
    .WithDescription("Token aktualisieren + Middleware durchlaufen")
    .WithName("FetchUser");

app.MapGet("/api/signOut", AuthenticationResource.SignOut)
    .WithSummary("Abmelden")
    .WithDescription("Abmelden und Token aus der Datenbank löschen")
    .WithName("SignOut");

app.MapPost("/auth", AuthenticationResource.Auth)
    .WithSummary("Authentifizieren")
    .WithDescription("Authentifizieren mit Name + Passwort und Tokens erstellen")
    .WithName("Auth");

#endregion

#region DashboardResource

app.MapGet("/api/getExams", DashboardResource.GetExams)
    .WithSummary("Prüfungen laden")
    .WithDescription("Prüfungen für eine Klasse ab einem bestimmten Datum abfragen")
    .WithName("GetExams");

app.MapGet("/api/getAppointments", DashboardResource.GetAppointments)
    .WithSummary("Termine laden")
    .WithDescription("Termine für eine Klasse ab einem bestimmtem Datum abfragen")
    .WithName("GetAppointments");

#endregion

#region TimetableResource

app.MapGet("/api/getLessonsPerDay", TimetableResource.GetLessonsPerDay)
    .WithSummary("Unterrichtsstunden pro Tag abfragen")
    .WithDescription("Unterrichtsstunden pro Tag abfragen für bestimmte Klasse mit Kalenderwoche und Jahr")
    .WithName("GetLessonsPerDay");

app.MapGet("/api/getLessonsPerWeek", TimetableResource.GetLessonsPerWeek)
    .WithSummary("Unterrichtsstunden pro Woche abfragen")
    .WithDescription("Unterrichtsstunden pro Woche abfragen für bestimmte Klasse mit Kalenderwoche und Jahr")
    .WithName("GetLessonsPerWeek");

app.MapGet("/api/getHours", TimetableResource.GetHours)
    .WithSummary("Stunden abfragen")
    .WithDescription("Stunden des Schultages abfragen")
    .WithName("GetHours");

app.MapGet("/api/getClasses", TimetableResource.GetClasses)
    .WithSummary("Klassen abfragen")
    .WithDescription("Alle Klassen des aktuellen Jahres abfragen")
    .WithName("GetClasses");

app.MapGet("/api/getReplacementsPerDay", TimetableResource.GetReplacementsPerDay)
    .WithSummary("Vertretungen pro Tag abfragen")
    .WithDescription("Alle Vertretungen von einer Klasse an einem bestimmten Tag abfragen")
    .WithName("GetReplacementsPerDay");

app.MapGet("/api/getReplacementsPerWeek", TimetableResource.GetReplacementsPerWeek)
    .WithSummary("Vertretungen pro Woche abfragen")
    .WithDescription("Alle Vertretungen von einer Klasse in einer bestimmten Woche abfragen")
    .WithName("GetReplacementsPerWeek");

#endregion

#region GrademanagerResource

app.MapGet("/api/getSubjects", GrademanagerResource.GetSubjects)
    .WithSummary("Fächer abfragen")
    .WithDescription("Alle Fächer holen")
    .WithName("GetSubjects");

app.MapGet("/api/getSubjectsPerClassAbbreviation", GrademanagerResource.GetSubjectsPerClassAbbreviation)
    .WithSummary("Fächer nach Klasse abfragen")
    .WithDescription("Alle Fächer für eine Klasse in einem bestimmten Schuljahr anhand der Klassen-Abkürzung abfragen")
    .WithName("GetSubjectsPerClassAbbreviation");

app.MapGet("/api/getGrades", GrademanagerResource.GetGrades)
    .WithSummary("Noten abfragen")
    .WithDescription("Alle Noten von einem Schüler in einem bestimmten Jahr abfragen")
    .WithName("GetGrades");

app.MapGet("/api/getStudentClasses", GrademanagerResource.GetStudentClasses)
    .WithSummary("Schülerklassen abfragen")
    .WithDescription("Alle Klassen in denen der Schüler war abfragen")
    .WithName("GetStudentClasses");

#endregion

#region TeacherDashboardResource

app.MapGet("/api/getTeacherExams", TeacherDashboardResource.GetTeacherExams)
    .WithSummary("Lehrer-Prüfungen abfragen")
    .WithDescription("Prüfungen, die ein Lehrer schreibt ab bestimmtem Datum abfragen")
    .WithName("GetTeacherExams");

app.MapGet("/api/getTeacherAppointments", TeacherDashboardResource.GetTeacherAppointments)
    .WithSummary("Lehrer-Termine abfragen")
    .WithDescription("Termine für einen Lehrer ab bestimmtem Datum abfragen")
    .WithName("GetTeacherAppointments");

#endregion

#region TeacherTimetableResource

app.MapGet("/api/getTeacherLessonsPerClassPerDay", TeacherTimetableResource.GetTeacherLessonsPerClassPerDay)
    .WithSummary("Lehrer-Unterrichte pro Klasse am Tag")
    .WithDescription("Lehrer-Unterrichte pro Tag, die er in einer bestimmten Klasse hat")
    .WithName("GetTeacherLessonsPerClassPerDay");

app.MapGet("/api/getTeacherLessonsPerClassPerWeek", TeacherTimetableResource.GetTeacherLessonsPerClassPerWeek)
    .WithSummary("Lehrer-Unterrichte pro Klasse in der Woche")
    .WithDescription("Lehrer-Unterrichte pro Woche, die er in einer bestimmten Klasse hat")
    .WithName("GetTeacherLessonsPerClassPerWeek");

app.MapGet("/api/getTeacherLessonsPerDay", TeacherTimetableResource.GetTeacherLessonsPerDay)
    .WithSummary("Lehrer-Unterrichte am Tag")
    .WithDescription("Lehrer-Unterrichte pro Tag abfragen")
    .WithName("GetTeacherLessonsPerDay");

app.MapGet("/api/getTeacherLessonsPerWeek", TeacherTimetableResource.GetTeacherLessonsPerWeek)
    .WithSummary("Lehrer-Unterrichte in der Woche")
    .WithDescription("Lehrer-Unterrichte pro Woche abfragen")
    .WithName("GetTeacherLessonsPerWeek");

app.MapGet("/api/getTeacherClasses", TeacherTimetableResource.GetTeacherClasses)
    .WithSummary("Lehrer-Klassen abfragen")
    .WithDescription("Klassen, die der Lehrer im aktuellen Schuljahr unterrichtet")
    .WithName("GetTeacherClasses");

app.MapGet("/api/getTeacherReplacementsPerClassPerDay", TeacherTimetableResource.GetTeacherReplacementsPerClassPerDay)
    .WithSummary("Lehrer-Vertretungen pro Klasse am Tag")
    .WithDescription("Lehrer-Vertretungen pro Tag, die er in einer bestimmten Klasse hat")
    .WithName("GetTeacherReplacementsPerClassPerDay");

app.MapGet("/api/getTeacherReplacementsPerClassPerWeek", TeacherTimetableResource.GetTeacherReplacementsPerClassPerWeek)
    .WithSummary("Lehrer-Vertretungen pro Klasse in der Woche")
    .WithDescription("Lehrer-Vertretungen pro Woche, die er in einer bestimmten Klasse hat")
    .WithName("GetTeacherReplacementsPerClassPerWeek");

app.MapGet("/api/getTeacherReplacementsPerDay", TeacherTimetableResource.GetTeacherReplacementsPerDay)
    .WithSummary("Lehrer-Vertretungen am Tag")
    .WithDescription("Lehrer-Vertretungen pro Tag abfragen")
    .WithName("GetTeacherReplacementsPerDay");

app.MapGet("/api/getTeacherReplacementsPerWeek", TeacherTimetableResource.GetTeacherReplacementsPerWeek)
    .WithSummary("Lehrer-Vertretungen in der Woche")
    .WithDescription("Lehrer-Vertretungen pro Woche abfragen")
    .WithName("GetTeacherReplacementsPerWeek");

#endregion

#region TeacherManagementResource

app.MapGet("/api/getTeacherTestClasses", TeacherManagementResource.GetTeacherTestClasses)
    .WithSummary("Lehrer-Prüfungsklassen abfragen")
    .WithDescription("Klassen, in denen der Lehrer noch Prüfungen schreibt abfragen")
    .WithName("GetTeacherTestClasses");

app.MapGet("/api/getTeacherExamEntries",  TeacherManagementResource.GetTeacherExamEntries)
    .WithSummary("Lehrer-Prüfungseinträge abfragen")
    .WithDescription("Prüfungen eines Lehrers ab einem bestimmten Datum abfragen")
    .WithName("GetTeacherExamEntries");

app.MapGet("/api/getStudentsPerClass", TeacherManagementResource.GetStudentsPerClass)
    .WithSummary("Schüler pro Klasse abfragen")
    .WithDescription("Schüler anzeigen, die für die Prüfung eine Note bekommen")
    .WithName("GetStudentsPerClass");

app.MapGet("/api/getRoomnumbers", TeacherManagementResource.GetRoomnumbers)
    .WithSummary("Raumnummern abfragen")
    .WithDescription("Alle Raumnummern abfragen")
    .WithName("GetRoomnumbers");

app.MapGet("/api/getGradesPerExamPerClass",  TeacherManagementResource.GetGradesPerExamPerClass)
    .WithSummary("Noten pro Prüfung abfragen")
    .WithDescription("Noten pro Klasse pro Prüfung holen")
    .WithName("GetGradesPerExamPerClass");

// Ohne Cast auf Delegate wird automatisch der RequestDelegate-Overload benutzt und es gibt keinen Rückgabewert
app.MapGet("/api/getSemesters", (Delegate)TeacherManagementResource.GetSemesters)
    .WithSummary("Halbjahre abfragen")
    .WithDescription("Halbjahr-Bezeichnungen abfragen")
    .WithName("GetSemesters");

app.MapPost("/api/changeTeacherExamEntry", TeacherManagementResource.ChangeTeacherExamEntry)
    .WithSummary("Prüfungseintrag bearbeiten")
    .WithDescription("Vorher erstellte Prüfung bearbeiten -> Datum, Von, Bis und Raumnummer anpassen")
    .WithName("ChangeTeacherExamEntry");

app.MapPost("/api/changeGradePerStudent",  TeacherManagementResource.ChangeGradePerStudent)
    .WithSummary("Note bearbeiten")
    .WithDescription("Note für einen Schüler erfassen")
    .WithName("ChangeGradePerStudent");

#endregion

#region AdministratorManagementResource

app.MapGet("/api/getTeachers", AdministratorManagementResource.GetTeachers)
    .WithSummary("Lehrer abfragen")
    .WithDescription("Alle Lehrer abfragen")
    .WithName("GetTeachers");

app.MapGet("/api/getSchoolyearDetails",  AdministratorManagementResource.GetSchoolyearDetails)
    .WithSummary("Schuljahr-Details abfragen")
    .WithDescription("Schuljahr abfragen")
    .WithName("GetSchoolyearDetails");

app.MapGet("/api/getCreatedExams",  AdministratorManagementResource.GetCreatedExams)
    .WithSummary("Erstellte Prüfungen abfragen")
    .WithDescription("Erstellten Prüfungen abfragen pro Klasse mit Fach und Lehrer")
    .WithName("GetCreatedExams");

app.MapGet("/api/getClassesOfNextYear",  AdministratorManagementResource.GetClassesOfNextYear)
    .WithSummary("Klassen des nächsten Jahres abfragen")
    .WithDescription("Klassen fürs nächste Jahr holen")
    .WithName("GetClassesOfNextYear");

app.MapGet("/api/getNextYearSubjectsPerClass",  AdministratorManagementResource.GetNextYearSubjectsPerClass)
    .WithSummary("Fächer des nächsten Jahres abfragen")
    .WithDescription("Fächer des nächsten Jahres pro Klasse abfragen")
    .WithName("GetNextYearSubjectsPerClass");

app.MapPost("/api/changeTeacherExams", AdministratorManagementResource.ChangeTeacherExams)
    .WithSummary("Prüfungen bearbeiten")
    .WithDescription("Prüfungen am Jahresanfang von der Verwaltung anlegen")
    .WithName("ChangeTeacherExams");

app.MapPost("/api/changeSchoolyearDetails", AdministratorManagementResource.ChangeSchoolyearDetails)
    .WithSummary("Schuljahr bearbeiten")
    .WithDescription("Notenschluss fürs 1. und 2. Halbjahr bearbeiten")
    .WithName("ChangeSchoolyearDetails");

#endregion

app.Run();
