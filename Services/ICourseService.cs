// using TmsApi.Entities;

// // dot issue
// namespace Tms.Api.Services;

// public interface ICourseService
// {
//     Task<Course?> GetByIdAsync(int id, CancellationToken ct);

//     Task<Course> CreateAsync(Course course, CancellationToken ct);
// }










// using Tms.Api.Dtos;

// namespace Tms.Api.Services;

// public interface ICourseService
// {




    
//     Task<CourseResponseDto?> GetByIdAsync(
//         int id,
//         CancellationToken ct);

//     Task<CourseResponseDto> CreateAsync(
//         CreateCourseRequest request,
//         CancellationToken ct);

//     Task<bool> CodeExistsAsync(string code, CancellationToken ct);

// }




// for module 6 session 2//

using Tms.Api.Dtos;

namespace Tms.Api.Services;

public interface ICourseService
{
    Task<CourseResponseDto?> GetByIdAsync(
        int id,
        CancellationToken ct);

    Task<CourseResponseDto> CreateAsync(
        CreateCourseRequest request,
        CancellationToken ct);

    Task<bool> CodeExistsAsync(
        string code,
        CancellationToken ct);
        
// only add this from the previous
    Task<PagedResponse<CourseResponseDto>> GetCoursesAsync(
        PagedRequest request,
        CancellationToken ct);
}