using Microsoft.AspNetCore.Mvc;
using Tms.Api.Data;
using Microsoft.EntityFrameworkCore;
namespace Tms.Api.Controllers;

[ApiController]
[Route("api/test")]
public class TestController(TmsDbContext context) : ControllerBase
{


// helper method

private static bool IsHonorRoll(decimal gpa)
{
    return gpa >= 3.5m;
}


// The new endpoint to test translation failure

[HttpGet("translation-fail")]
public IActionResult TestTranslationFail()
{
    Console.WriteLine(
        "\n>>> STEP 1: Running non-translatable query..."
    );

    try
    {
        var students = context.Students
        // the cause of the failure
            // .Where(s => IsHonorRoll(s.GPA))
            // .ToList();

            //fixed
             .AsEnumerable()
             .Where(s => IsHonorRoll(s.GPA))
             .ToList();

        return Ok(students);
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $">>> EXCEPTION CAUGHT: {ex.Message}\n"
        );

        return BadRequest(new
        {
            Message = ex.Message
        });
    }
}


    [HttpGet("deferred")]
    public IActionResult TestDeferred()
    {
        Console.WriteLine(
            "\n>>> STEP 1: Building the query object (no database contact)..."
        );


        var query = context.Students
            .Where(s => s.GPA >= 3.0m);


        Console.WriteLine(
            ">>> STEP 2: Appending a sorting clause..."
        );


        var orderedQuery = query
            .OrderBy(s => s.Name);


        Console.WriteLine(
            ">>> STEP 3: Materializing query into a C# List..."
        );


        var results = orderedQuery.ToList();


        Console.WriteLine(
            ">>> STEP 4: Materialization finished. List populated.\n"
        );


        return Ok(results);
    }

    [HttpGet("nplusone")]
public async Task<IActionResult> TestNPlusOne(
    CancellationToken cancellationToken)
{
    Console.WriteLine("\n===== N+1 Demo =====");

    var students = await context.Students
        .AsNoTracking()
        .ToListAsync(cancellationToken);

    foreach (var student in students)
    {
        var count = await context.Enrollments
            .AsNoTracking()
            .CountAsync(
                e => e.StudentId == student.Id,
                cancellationToken);

        Console.WriteLine(
            $"{student.Name}: {count} enrollments");
    }

    return Ok();

}

[HttpGet("nplusone-fixed")]
public async Task<IActionResult> TestNPlusOneFixed(
    CancellationToken cancellationToken)
{
    Console.WriteLine("\n===== Fixed Query =====");

    var report = await context.Students
        .AsNoTracking()
        .Select(s => new
        {
            s.Name,
            EnrollmentCount = s.Enrollments.Count
        })
        .ToListAsync(cancellationToken);

    foreach (var student in report)
    {
        Console.WriteLine(
            $"{student.Name}: {student.EnrollmentCount} enrollments");
    }

    return Ok(report);
}


// bulk update endpoint

[HttpPost("archive")]
public async Task<IActionResult> Archive(
    CancellationToken cancellationToken)
{
    var cutoff = DateTime.UtcNow.AddMonths(-1);

    await context.Enrollments
        .Where(e => e.EnrolledAt < cutoff)
        .ExecuteUpdateAsync(
            s => s.SetProperty(
                e => e.IsArchived,
                true),
            cancellationToken);

    return Ok("Archive completed.");
}
}