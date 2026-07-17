// using Microsoft.AspNetCore.Mvc;

// [ApiController]
// [Route("api/enrollments")]
// public class EnrollmentsController(IEnrollmentService enrollmentService) : ControllerBase
// {
//     // GET /api/enrollments
//     [HttpGet]
//     public async Task<IActionResult> GetAll()
//     {
//         var enrollments = await enrollmentService.GetAllAsync();
//         return Ok(enrollments);
//     }

//     // GET /api/enrollments/{id}
//     [HttpGet("{id}")]
//     public async Task<IActionResult> GetById(string id)
//     {
//         var record = await enrollmentService.GetByIdAsync(id);

//         return record is not null
//             ? Ok(record)
//             : NotFound();
//     }

//     // POST /api/enrollments
//     [HttpPost]
//     public async Task<IActionResult> Create([FromBody] CreateEnrollmentRequest request)
//     {
//         var record = await enrollmentService.EnrollAsync(
//             request.StudentId,
//             request.CourseCode);

//         return CreatedAtAction(
//             nameof(GetById),
//             new { id = record.Id },
//             record);
//     }


// // DELETE /api/enrollments/{id} returns 204 or 404
// [HttpDelete("{id}")]
// public async Task<IActionResult> Delete(string id)
// {
// var deleted = await enrollmentService.DeleteAsync(id);return deleted ? NoContent() : NotFound();
// }




// }

// // Request model
// public record CreateEnrollmentRequest(
//     string StudentId,
//     string CourseCode);


using Microsoft.AspNetCore.Mvc;
using Tms.Api.Dtos;
using Tms.Api.Services;

namespace Tms.Api.Controllers;

[ApiController]
//[Route("api/courses/{courseId:int}/enrollments")]
// updated to metadata by satisfiying module 6 session 3
[Route("api/courses/{courseId:int}/enrollments")]
[Tags("Enrollments")]
[Produces("application/json")]
[ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status500InternalServerError)]


public class EnrollmentsController(
    ICourseService courseService,
    IEnrollmentService enrollmentService) : ControllerBase
{


    [HttpGet("{id:int}", Name = nameof(GetEnrollment))]
  //updated by adding this metadata on this getEnrollment
    [ProducesResponseType(
    typeof(EnrollmentResponseDto),
    StatusCodes.Status200OK)]

[ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status404NotFound)]

[EndpointSummary(
    "Get one enrolment for a course")]

    public async Task<IActionResult> GetEnrollment(
        int courseId,
        int id,
        CancellationToken ct)
    {
        var enrollment = await enrollmentService.GetByIdAsync(
            courseId,
            id,
            ct);

        return enrollment is not null
            ? Ok(enrollment)
            : NotFound();
    }

    [HttpPost]
// module 6 session 3 adding metadata for the post endpoint
[ProducesResponseType(
    typeof(EnrollmentResponseDto),
    StatusCodes.Status201Created)]

[ProducesResponseType(
    typeof(ValidationProblemDetails),
    StatusCodes.Status400BadRequest)]

[ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status404NotFound)]

[ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status409Conflict)]

[EndpointSummary(
    "Enrol a student in a course")]

[EndpointDescription(
    "Returns 404 if the course does not exist, 409 if the course has reached MaxCapacity.")]
    

    public async Task<IActionResult> EnrollStudent(
        int courseId,
        EnrollStudentRequest request,
        CancellationToken ct)
    {
        // 404 first
        var course = await courseService.GetByIdAsync(courseId, ct);

        if (course is null)
            return NotFound();

        // Then capacity check
        if (course.EnrollmentCount >= course.MaxCapacity)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Course is full",
                Detail =
                    $"Course '{course.Title}' has reached its maximum capacity of {course.MaxCapacity}.",
                Status = StatusCodes.Status409Conflict
            });
        }

        var enrollment = await enrollmentService.CreateAsync(
            courseId,
            request,
            ct);

        return CreatedAtAction(
            nameof(GetEnrollment),
            new { courseId, id = enrollment.Id },
            enrollment);
    }


// module 6 session 3//

    [HttpGet(Name = "ListCourseEnrollments")]
    //updated module 6 session 3 by adding metadata
    [ProducesResponseType(
    typeof(IReadOnlyList<EnrollmentResponseDto>),
    StatusCodes.Status200OK)]

[ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status404NotFound)]

[EndpointSummary(
    "List enrolments for a course")]

    
public async Task<IActionResult> GetEnrollments(
    int courseId,
    CancellationToken ct)
{
    var course = await courseService.GetByIdAsync(courseId, ct);

    if (course is null)
        return NotFound();

    var enrollments =
        await enrollmentService.GetByCourseAsync(courseId, ct);

    return Ok(enrollments);
}
}