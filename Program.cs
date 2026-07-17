// using Microsoft.AspNetCore.Authentication;
// using Microsoft.Extensions.Options;




// var builder = WebApplication.CreateBuilder(args);

// // ===============================
// // Services
// // ===============================

// // Fake authentication only for this middleware exercise.
// // It allows ASP.NET Core authorization pipeline to work.
// builder.Services
//     .AddAuthentication("ExerciseScheme")
//     .AddScheme<AuthenticationSchemeOptions, ExerciseAuthenticationHandler>(
//         "ExerciseScheme", null);

// builder.Services.AddAuthorization();

// // Enable DI validation
// builder.Host.UseDefaultServiceProvider(options =>
// {
//     options.ValidateScopes = true;
//     options.ValidateOnBuild = true;
// });

// // Register services
// builder.Services.AddSingleton<EnrollmentWorker>();

// builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();

// // Other services
// builder.Services.AddAuthentication();
// builder.Services.AddAuthorization();

// var app = builder.Build();

// // ===============================
// // Middleware Pipeline
// // ===============================

// // Custom logging middleware MUST be first
// app.UseMiddleware<RequestLoggingMiddleware>();


// // Exception handling will be added later
// // app.UseExceptionHandler();

// app.UseHttpsRedirection();

// app.UseRouting();

// app.UseAuthentication();

// app.UseAuthorization();


// // ===============================
// // Endpoints
// // ===============================

// app.MapGet("/api/assessments/results", () =>
// {
//     return Results.Ok(new
//     {
//         Message = "Assessment results retrieved successfully."
//     });
// })
// .RequireAuthorization();


// app.Run();


// // =================================================
// // Fake Authentication Handler for Exercise Only
// // =================================================

// public class ExerciseAuthenticationHandler 
//     : AuthenticationHandler<AuthenticationSchemeOptions>
// {
//     public ExerciseAuthenticationHandler(
//         IOptionsMonitor<AuthenticationSchemeOptions> options,
//         ILoggerFactory logger,
//         System.Text.Encodings.Web.UrlEncoder encoder)
//         : base(options, logger, encoder)
//     {
//     }


//     protected override Task<AuthenticateResult> HandleAuthenticateAsync()
//     {
//         return Task.FromResult(
//             AuthenticateResult.NoResult()
//         );
//     }
// }




// // using Microsoft.AspNetCore.Authentication;
// using Microsoft.Extensions.Options;

// var builder = WebApplication.CreateBuilder(args);

// // Enable DI validation
// builder.Host.UseDefaultServiceProvider(options =>
// {
//     options.ValidateScopes = true;
//     options.ValidateOnBuild = true;
// });

// // Authentication (only for the middleware exercise)


// builder.Services.AddAuthorization();

// // Exercise 2 registrations
// builder.Services.AddSingleton<EnrollmentWorker>();
// builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();

// builder.Services.AddOptions<PaymentOptions>()
//     .BindConfiguration("Payments")
//     .ValidateDataAnnotations()
//     .ValidateOnStart();

// var app = builder.Build();

// app.UseMiddleware<RequestLoggingMiddleware>();

// // app.UseExceptionHandler();

// app.UseHttpsRedirection();

// app.UseRouting();

// // app.UseAuthentication();

// app.UseAuthorization();

// app.MapGet("/api/assessments/results", () =>
// {
//     return Results.Ok(new
//     {
//         Message = "Assessment results retrieved successfully."
//     });
// });
// // .RequireAuthorization();

// app.MapControllers();
// builder.Services.AddControllers();

// app.Run();

// // ExerciseAuthenticationHandler remains here only if you're still testing Exercise 1.






// using Microsoft.Extensions.Options;
// using Scalar.AspNetCore;

// var builder = WebApplication.CreateBuilder(args);

// // Validate dependency injection
// builder.Host.UseDefaultServiceProvider(options =>
// {
//     options.ValidateScopes = true;
//     options.ValidateOnBuild = true;
// });

// // MVC Controllers
// builder.Services.AddControllers();


// // Services
// builder.Services.AddProblemDetails();

// builder.Services.AddOpenApi();

// builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
// builder.Services.AddSingleton<EnrollmentWorker>();


// // Options
// builder.Services.AddOptions<PaymentOptions>()
//     .BindConfiguration("Payments")
//     .ValidateDataAnnotations()
//     .ValidateOnStart();

// // Authorization
// builder.Services.AddAuthorization();
// var app = builder.Build();

// if (app.Environment.IsDevelopment())
// {
//     app.MapOpenApi();

//     app.MapScalarApiReference();
// }
// else
// {
    
// }

// // Middleware
// app.UseMiddleware<RequestLoggingMiddleware>();

// app.UseExceptionHandler();

// app.UseStatusCodePages();

// app.UseHttpsRedirection();

// app.UseRouting();

// // app.UseAuthentication();   // Enable later when authentication is configured

// app.UseAuthorization();

// // Temporary endpoint
// app.MapGet("/api/assessments/results", () =>
// {
//     return Results.Ok(new
//     {
//         Message = "Assessment results retrieved successfully."
//     });
// });

// // Controllers
// app.MapControllers();


// app.MapGet("/api/error", () =>
// {
//     throw new TmsDatabaseException(
//         "Simulated database failure for ProblemDetails testing");
// });

// app.Run();


// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Logging;
// using Tms.Api.Data;
// using Tms.Api.Entities;
// using Scalar.AspNetCore;
// using Tms.Api.Services;

// var builder = WebApplication.CreateBuilder(args);

// // =====================================================
// // Validate Dependency Injection
// // =====================================================
// builder.Host.UseDefaultServiceProvider(options =>
// {
//     options.ValidateScopes = true;
//     options.ValidateOnBuild = true;
// });

// // =====================================================
// // Services
// // =====================================================

// // MVC Controllers
// builder.Services.AddControllers();

// // Authorization (Authentication will be added in a later lab)
// builder.Services.AddAuthorization();

// // RFC 9457 ProblemDetails
// builder.Services.AddProblemDetails();

// // OpenAPI (required for Scalar)
// builder.Services.AddOpenApi();


//     // Register TmsDbContext scoped for incoming HTTP requests
// builder.Services.AddDbContext<TmsDbContext>(options =>
// {
//     options.UseNpgsql(
//         builder.Configuration.GetConnectionString("TmsDatabase"));

//     options.LogTo(
//         Console.WriteLine,
//         LogLevel.Information);

//     options.EnableSensitiveDataLogging();
// });
    

// // Application Services
// builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
// builder.Services.AddSingleton<EnrollmentWorker>();

// // Strongly-typed configuration
// builder.Services.AddOptions<PaymentOptions>()
//     .BindConfiguration("Payments")
//     .ValidateDataAnnotations()
//     .ValidateOnStart();

// // Register CourseService and ICourseService (should have using Tms.Api.Services;)
// builder.Services.AddScoped<ICourseService, CourseService>();
// builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();

// var app = builder.Build();

// // =====================================================
// // Development-only features
// // =====================================================
// if (app.Environment.IsDevelopment())
// {
//     app.MapOpenApi();
//     app.MapScalarApiReference();
// }

// // =====================================================
// // Middleware Pipeline
// // =====================================================

// // Custom Correlation ID / Request Logging
// app.UseMiddleware<RequestLoggingMiddleware>();

// // Global exception handling
// app.UseExceptionHandler();

// // Convert empty status codes (404, etc.) into ProblemDetails responses
// app.UseStatusCodePages();

// app.UseHttpsRedirection();

// app.UseRouting();

// // Authentication comes in a later lab
// // app.UseAuthentication();

// app.UseAuthorization();

// // =====================================================
// // Temporary endpoint from earlier exercises
// // =====================================================
// app.MapGet("/api/assessments/results", () =>
// {
//     return Results.Ok(new
//     {
//         Message = "Assessment results retrieved successfully."
//     });
// });

// // =====================================================
// // Test endpoint for ProblemDetails
// // =====================================================
// app.MapGet("/api/error", () =>
// {
//     throw new TmsDatabaseException(
//         "Simulated database failure for ProblemDetails testing");
// });

// // =====================================================
// // MVC Controllers
// // =====================================================
// app.MapControllers();

// //seeder
// using (var scope = app.Services.CreateScope())
// {
//     var context = scope.ServiceProvider
//         .GetRequiredService<TmsDbContext>();

//     context.Database.Migrate();

//     if (!context.Students.Any())
//     {
//         var students = new List<Student>
//         {
//             new()
//             {
//                 RegistrationNumber = "TMS-2026-0001",
//                 Name = "Alice Smith",
//                 GPA = 3.8m,
//                 IsActive = true
//             },

//             new()
//             {
//                 RegistrationNumber = "TMS-2026-0002",
//                 Name = "Bob Jones",
//                 GPA = 2.9m,
//                 IsActive = true
//             },

//             new()
//             {
//                 RegistrationNumber = "TMS-2026-0003",
//                 Name = "Charlie Brown",
//                 GPA = 3.4m,
//                 IsActive = false
//             },

//             new()
//             {
//                 RegistrationNumber = "TMS-2026-0004",
//                 Name = "Diana Prince",
//                 GPA = 3.9m,
//                 IsActive = true
//             },

//             new()
//             {
//                 RegistrationNumber = "TMS-2026-0005",
//                 Name = "Evan Wright",
//                 GPA = 2.5m,
//                 IsActive = true
//             }
//         };


//         context.Students.AddRange(students);


//         var courses = new List<Course>
//         {
//             new()
//             {
//                 Code = "CS-101",
//                 Title = "Introduction to Computer Science",
//                 MaxCapacity = 30
//             },

//             new()
//             {
//                 Code = "CS-201",
//                 Title = "Data Structures and Algorithms",
//                 MaxCapacity = 25
//             },

//             new()
//             {
//                 Code = "MAT-101",
//                 Title = "Calculus I",
//                 MaxCapacity = 40
//             }
//         };


//         context.Courses.AddRange(courses);

//         context.SaveChanges();


//         var enrollments = new List<Enrollment>
//         {
//             new()
//             {
//                 StudentId = students[0].Id,
//                 CourseId = courses[0].Id,
//                 Grade = 4.0m
//             },

//             new()
//             {
//                 StudentId = students[0].Id,
//                 CourseId = courses[1].Id,
//                 Grade = 3.6m
//             },

//             new()
//             {
//                 StudentId = students[1].Id,
//                 CourseId = courses[0].Id,
//                 Grade = 2.8m
//             },

//             new()
//             {
//                 StudentId = students[3].Id,
//                 CourseId = courses[1].Id,
//                 Grade = 3.9m
//             }
//         };


//         context.Enrollments.AddRange(enrollments);

//         context.SaveChanges();
//     }
// }

// app.Run();


// ----- session 6----- //

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Scalar.AspNetCore;
using Tms.Api.Data;
using Tms.Api.Entities;
using Tms.Api.Services;
using Tms.Api.Filters;

var builder = WebApplication.CreateBuilder(args);


// =====================================================
// Dependency Injection Validation
// =====================================================

builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});


// =====================================================
// Framework Services
// =====================================================


//  I coment out the builder service and replace it because of module 6 session 2


//builder.Services.AddControllers();

builder.Services.AddControllers(options =>
{
    options.Filters.Add<AuditLogFilter>();
});




builder.Services.AddAuthorization();

builder.Services.AddProblemDetails();

builder.Services.AddOpenApi();


// =====================================================
// Database
// =====================================================

builder.Services.AddDbContext<TmsDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("TmsDatabase"));

    options.LogTo(
        Console.WriteLine,
        LogLevel.Information);

    options.EnableSensitiveDataLogging();
});


// =====================================================
// Application Services
// =====================================================

builder.Services.AddScoped<ICourseService, CourseService>();

builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();


// Keep only if M4 worker is still required
builder.Services.AddScoped<EnrollmentWorker>();


// =====================================================
// Options
// =====================================================

builder.Services.AddOptions<PaymentOptions>()
    .BindConfiguration("Payments")
    .ValidateDataAnnotations()
    .ValidateOnStart();



var app = builder.Build();


// =====================================================
// OpenAPI + Scalar
// =====================================================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference();
}


// =====================================================
// Middleware Pipeline
// =====================================================

app.UseMiddleware<RequestLoggingMiddleware>();

app.UseExceptionHandler();

app.UseStatusCodePages();

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();


// =====================================================
// Temporary Test Endpoint
// =====================================================

app.MapGet("/api/assessments/results", () =>
{
    return Results.Ok(new
    {
        Message = "Assessment results retrieved successfully."
    });
});


// ProblemDetails test endpoint
app.MapGet("/api/error", () =>
{
    throw new TmsDatabaseException(
        "Simulated database failure for ProblemDetails testing");
});


// =====================================================
// Controllers
// =====================================================

app.MapControllers();


// =====================================================
// Database Migration + Seeder
// =====================================================

// using (var scope = app.Services.CreateScope())
// {
//     var context = scope.ServiceProvider
//         .GetRequiredService<TmsDbContext>();

//     context.Database.Migrate();


//     if (!context.Students.Any())
//     {
//         var students = new List<Student>
//         {
//             new()
//             {
//                 RegistrationNumber = "TMS-2026-0001",
//                 Name = "Alice Smith",
//                 GPA = 3.8m,
//                 IsActive = true
//             },

//             new()
//             {
//                 RegistrationNumber = "TMS-2026-0002",
//                 Name = "Bob Jones",
//                 GPA = 2.9m,
//                 IsActive = true
//             },

//             new()
//             {
//                 RegistrationNumber = "TMS-2026-0003",
//                 Name = "Charlie Brown",
//                 GPA = 3.4m,
//                 IsActive = false
//             },

//             new()
//             {
//                 RegistrationNumber = "TMS-2026-0004",
//                 Name = "Diana Prince",
//                 GPA = 3.9m,
//                 IsActive = true
//             },

//             new()
//             {
//                 RegistrationNumber = "TMS-2026-0005",
//                 Name = "Evan Wright",
//                 GPA = 2.5m,
//                 IsActive = true
//             }
//         };


//         context.Students.AddRange(students);


//         var courses = new List<Course>
//         {
//             new()
//             {
//                 Code = "CS-101",
//                 Title = "Introduction to Computer Science",
//                 MaxCapacity = 30
//             },

//             new()
//             {
//                 Code = "CS-201",
//                 Title = "Data Structures and Algorithms",
//                 MaxCapacity = 25
//             },

//             new()
//             {
//                 Code = "MAT-101",
//                 Title = "Calculus I",
//                 MaxCapacity = 40
//             }
//         };


//         context.Courses.AddRange(courses);


//         context.SaveChanges();


//         var enrollments = new List<Enrollment>
//         {
//             new()
//             {
//                 StudentId = students[0].Id,
//                 CourseId = courses[0].Id,
//                 Grade = 4.0m
//             },

//             new()
//             {
//                 StudentId = students[0].Id,
//                 CourseId = courses[1].Id,
//                 Grade = 3.6m
//             },

//             new()
//             {
//                 StudentId = students[1].Id,
//                 CourseId = courses[0].Id,
//                 Grade = 2.8m
//             },

//             new()
//             {
//                 StudentId = students[3].Id,
//                 CourseId = courses[1].Id,
//                 Grade = 3.9m
//             }
//         };


//         context.Enrollments.AddRange(enrollments);

//         context.SaveChanges();
//     }
// }



    //   FOR MODULE 6 SESSION 2  //


if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<TmsDbContext>();

    await Tms.Api.Persistence.DataSeeder.SeedAsync(context);
}



app.Run();