// using Tms.Api.Dtos;

// namespace Tms.Api.Services;

// public interface IEnrollmentService
// {
//     Task<EnrollmentResponseDto?> GetByIdAsync(
//         int courseId,
//         int id,
//         CancellationToken ct);

//     Task<EnrollmentResponseDto> CreateAsync(
//         int courseId,
//         EnrollStudentRequest request,
//         CancellationToken ct);
// }



using Tms.Api.Dtos;

namespace Tms.Api.Services;

public interface IEnrollmentService
{
    Task<EnrollmentResponseDto?> GetByIdAsync(
        int courseId,
        int id,
        CancellationToken ct);

    Task<EnrollmentResponseDto> CreateAsync(
        int courseId,
        EnrollStudentRequest request,
        CancellationToken ct);


// module 6 session 3//
        Task<IReadOnlyList<EnrollmentResponseDto>> GetByCourseAsync(
    int courseId,
    CancellationToken ct);
}