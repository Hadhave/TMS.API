// using Microsoft.AspNetCore.Mvc;
// using TmsApi.Entities;
// using Tms.Api.Services;
// using Tms.Api.Dtos;

// namespace Tms.Api.Controllers;

// [ApiController]
// [Route("api/courses")]
// public class CoursesController(ICourseService courseService) : ControllerBase
// {
//     [HttpGet("{id:int}", Name = nameof(GetCourseById))]
//     public async Task<IActionResult> GetCourseById(
//         int id,
//         CancellationToken ct)
//     {
//         var course = await courseService.GetByIdAsync(id, ct);

//         if (course is null)
//             return NotFound();

//         return Ok(course);
//     }

//     [HttpPost]
//     public async Task<IActionResult> CreateCourse(
//         Course course,
//         CancellationToken ct)
//     {
//         var result = await courseService.CreateAsync(course, ct);

//         return CreatedAtAction(
//             nameof(GetCourseById),
//             new { id = result.Id },
//             result);
//     }
// }


using Microsoft.AspNetCore.Mvc;
using Tms.Api.Dtos;
using Tms.Api.Services;

namespace Tms.Api.Controllers;

[ApiController]
[Route("api/courses")]

// comment out the below line for module 6 session 3

//public class CoursesController(ICourseService courseService) : ControllerBase
public class CoursesController(
    ICourseService courseService,
    LinkGenerator linkGenerator) : ControllerBase

{

    //because of module 6 session 3//


    // [HttpGet("{id:int}", Name = nameof(GetCourseById))]
    // public async Task<IActionResult> GetCourseById(
    //     int id,
    //     CancellationToken ct)
    // {
    //     var course = await courseService.GetByIdAsync(id, ct);

    //     if (course is null)
    //         return NotFound();

    //     return Ok(course);
    // }


[HttpGet("{id:int}", Name = nameof(GetCourseById))]

// module 6 session 3 adding the metadata for the endpoint to be used in the swagger documentation
[ProducesResponseType(
    typeof(CourseDetailDto),
    StatusCodes.Status200OK)]

[ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status404NotFound)]

[EndpointSummary("Get a course by ID")]

[EndpointDescription(
    "Returns course details with HATEOAS links. Returns 404 if the course does not exist.")]


public async Task<IActionResult> GetCourseById(
    int id,
    CancellationToken ct)
{
    var course = await courseService.GetByIdAsync(id, ct);

    if (course is null)
        return NotFound();


    var coursePath = linkGenerator.GetPathByName(
        HttpContext,
        nameof(GetCourseById),
        new { id });


    var enrollmentsPath = linkGenerator.GetPathByAction(
        HttpContext,
        action: "GetEnrollments",
        controller: "Enrollments",
        values: new { courseId = id });


    var links = new List<LinkDto>
    {
        new(
            coursePath!,
            "self",
            "GET"),

        new(
            coursePath!,
            "update",
            "PUT"),

        new(
            coursePath!,
            "delete",
            "DELETE"),

        new(
            enrollmentsPath!,
            "enrollments",
            "GET")
    };


    if (course.EnrollmentCount < course.MaxCapacity)
    {
        links.Add(
            new LinkDto(
                enrollmentsPath!,
                "enroll",
                "POST"));
    }


    var detail = new CourseDetailDto
    {
        Id = course.Id,
        Code = course.Code,
        Title = course.Title,
        MaxCapacity = course.MaxCapacity,
        EnrollmentCount = course.EnrollmentCount,
        Links = links
    };


    return Ok(detail);
}

    // module 6 session 1 //

    // [HttpPost]
    // public async Task<IActionResult> CreateCourse(
    //     CreateCourseRequest request,
    //     CancellationToken ct)
    // {
    //     var result = await courseService.CreateAsync(request, ct);

    //     return CreatedAtAction(
    //         nameof(GetCourseById),
    //         new { id = result.Id },
    //         result);
    // }

    [HttpPost]
    //added the below attributes for module 6 session 3 to add metadata for the endpoint to be used in the swagger documentation
    [ProducesResponseType(
    typeof(CourseResponseDto),
    StatusCodes.Status201Created)]

[ProducesResponseType(
    typeof(ValidationProblemDetails),
    StatusCodes.Status400BadRequest)]

[ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status409Conflict)]

[EndpointSummary("Create a new course")]

[EndpointDescription(
    "Creates a course with a unique code. Returns 409 if the course code already exists.")]


public async Task<IActionResult> CreateCourse(
    CreateCourseRequest request,
    CancellationToken ct)
{
    if (await courseService.CodeExistsAsync(request.Code, ct))
    {
        return Conflict(new ProblemDetails
        {
            Title = "Course code already exists",
            Detail = $"A course with code '{request.Code}' is already registered.",
            Status = StatusCodes.Status409Conflict
        });
    }

    var result = await courseService.CreateAsync(request, ct);

    return CreatedAtAction(
        nameof(GetCourseById),
        new { id = result.Id },
        result);
}

// //module 6 session 2//

// [HttpGet]
// public async Task<IActionResult> GetCourses(
//     [FromQuery] PagedRequest request,
//     CancellationToken ct)
// {
//     var result = await courseService.GetCoursesAsync(request, ct);

//     return Ok(result);
// }



// module 6 session 3 replace the session 2 module 3//

[HttpGet]
[ProducesResponseType(
    typeof(PagedResponse<CourseResponseDto>),
    StatusCodes.Status200OK)]
[EndpointSummary("List courses with pagination")]
[EndpointDescription(
    "Returns a paginated, optionally filtered list of TMS courses. PageSize is capped at 50.")]
public async Task<IActionResult> GetCourses(
    [FromQuery] PagedRequest request,
    CancellationToken ct)
{
    var result = await courseService.GetCoursesAsync(request, ct);

    return Ok(result);
}
}