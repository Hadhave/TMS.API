using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tms.Api.Data;

namespace Tms.Api.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController(TmsDbContext context) : ControllerBase
{
    


// session 5 two begins with paggination

[HttpGet("top-courses")]
public async Task<IActionResult> TopCourses(
    CancellationToken cancellationToken)
{
    var courses = await context.Courses
        .Select(c => new
        {
            c.Title,
            EnrollmentCount = c.Enrollments.Count
        })
        .OrderByDescending(c => c.EnrollmentCount)
        .Take(5)
        .ToListAsync(cancellationToken);

    return Ok(courses);
}

[HttpGet("students")]
public async Task<IActionResult> GetStudents(
    int page = 1,
    CancellationToken cancellationToken = default)
{
    const int pageSize = 20;

    var students = await context.Students
        .OrderBy(s => s.Name)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync(cancellationToken);

    return Ok(students);
}


//-----------------------------//--------------------------------//

    [HttpGet("active-students-count")]
public async Task<IActionResult> ActiveStudentsCount()
{
    var count = await context.Students
        .Where(s => s.IsActive && s.GPA >= 3.0m)
        .CountAsync();

    return Ok(new
    {
        Count = count
    });
}

[HttpGet("course-enrollments")]
public async Task<IActionResult> CourseEnrollments()
{
    var list = await context.Courses
        .Select(c => new
        {
            c.Title,
            EnrollmentCount = c.Enrollments.Count
        })
        .OrderByDescending(x => x.EnrollmentCount)
        .ToListAsync();

    return Ok(list);
}
[HttpGet("average-gpa")]
public async Task<IActionResult> AverageGpa()
{
    var list = await context.Enrollments
        .GroupBy(e => e.Course.Title)
        .Select(g => new
        {
            Course = g.Key,
            AverageGPA = g.Average(e => e.Student.GPA)
        })
        .ToListAsync();

    return Ok(list);
}
[HttpGet("students-without-enrollments")]
public async Task<IActionResult> StudentsWithoutEnrollments()
{
    var list = await context.Students
        .Where(s => !s.Enrollments.Any())
        .Select(s => s.Name)
        .ToListAsync();

    return Ok(list);
}
[HttpGet("students-without-enrollments-leftjoin")]
public async Task<IActionResult> StudentsWithoutEnrollmentsLeftJoin()
{
    var list = await context.Students
        .LeftJoin(
            context.Enrollments,
            s => s.Id,
            e => e.StudentId,
            (s, e) => new { s, e })
        .Where(x => x.e == null)
        .Select(x => x.s.Name)
        .ToListAsync();

    return Ok(list);
}
}