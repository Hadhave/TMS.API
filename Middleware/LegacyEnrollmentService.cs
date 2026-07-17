

// // --- The contract --- 
// public interface IEnrollmentService
// {
// Task<EnrollmentRecord> EnrollAsync(string studentId, string courseCode);
// Task<EnrollmentRecord?> GetByIdAsync(string id);


// Task<IReadOnlyList<EnrollmentRecord>> GetAllAsync();
// Task<bool> DeleteAsync(string id);
// }


// // --- The in-memory implementation --- 

// public class EnrollmentService : IEnrollmentService
// {
// private readonly Dictionary<string, EnrollmentRecord> _store = new();
// private readonly ILogger<EnrollmentService> _logger;
// public EnrollmentService(ILogger<EnrollmentService> logger)
// { _logger = logger;
// }


// public Task<EnrollmentRecord> EnrollAsync(string studentId, string courseCode)
// {
// var id = Guid.NewGuid().ToString("N")[..8];

// var existing = _store.Values
//     .FirstOrDefault(e =>
//         e.StudentId == studentId &&
//         e.CourseCode == courseCode);

// if (existing is not null)
// {
//     _logger.LogWarning(
//         "Duplicate enrollment attempt {StudentId} already in {CourseCode} (record {EnrollmentId})",
//         studentId,
//         courseCode,
//         existing.Id);

//     return Task.FromResult(existing);
// }




// var record = new EnrollmentRecord(id,
//  studentId, 
//  courseCode,
//   DateTime.UtcNow);
//  _store[id] = record; 
//  _logger.LogInformation( "Enrolled {StudentId} in {CourseCode} record {EnrollmentId}", studentId, courseCode, id);
// return Task.FromResult(record);
// }



// public Task<EnrollmentRecord?> GetByIdAsync(string id)
// { _store.TryGetValue(id, out var record);


//   if (record is null)
//     {
//         _logger.LogWarning(
//             "Enrollment {EnrollmentId} not found",
//             id);
//     }


// return Task.FromResult(record);
// }


// public Task<IReadOnlyList<EnrollmentRecord>> GetAllAsync(){
// IReadOnlyList<EnrollmentRecord> all = _store.Values.ToList();return Task.FromResult(all);
// }

// public Task<bool> DeleteAsync(string id)
// {
//     var removed = _store.Remove(id);

//     if (removed)
//     {
//         _logger.LogInformation(
//             "Deleted enrollment {EnrollmentId}",
//             id);
//     }
//     else
//     {
//         _logger.LogWarning(
//             "Delete failed enrollment {EnrollmentId} not found",
//             id);
//     }

//     return Task.FromResult(removed);
// }

// }

// // --- The data shape --- 


// public record EnrollmentRecord(
// string Id, string StudentId, string CourseCode, DateTime EnrolledAt);




// it fails because it must independent session 6//




// using Microsoft.EntityFrameworkCore;
// using Tms.Api.Data;
// using Tms.Api.Entities;
// using Tms.Api.Dtos;

// namespace Tms.Api.legacy;


// // this is the cause of error b/n M4 and M6 by repeated definition of EnrollmentService class. So, I have renamed the second one to LegacyEnrollmentService to avoid conflict.
// public class LegacyEnrollmentService(




//     TmsDbContext context,
//     ILogger<EnrollmentService> logger)
//     : IEnrollmentService
// {
//     public Task<EnrollmentResponseDto?> GetByIdAsync(
//         int courseId,
//         int id,
//         CancellationToken ct)
//     {
//         return context.Enrollments
//             .AsNoTracking()
//             .Where(e => e.Id == id && e.CourseId == courseId)
//             .Select(e => new EnrollmentResponseDto(
//                 e.Id,
//                 e.CourseId,
//                 e.StudentId,
//                 e.EnrolledAt))
//             .FirstOrDefaultAsync(ct);
//     }

//     public async Task<EnrollmentResponseDto> CreateAsync(
//         int courseId,
//         EnrollStudentRequest request,
//         CancellationToken ct)
//     {
//         var enrollment = new Enrollment
//         {
//             CourseId = courseId,
//             StudentId = request.StudentId,
//             EnrolledAt = DateTime.UtcNow
//         };

//         context.Enrollments.Add(enrollment);

//         await context.SaveChangesAsync(ct);

//         logger.LogInformation(
//             "Student {StudentId} enrolled in course {CourseId}",
//             request.StudentId,
//             courseId);

//         return (await GetByIdAsync(courseId, enrollment.Id, ct))!;
//     }
// }






using Microsoft.Extensions.Logging;

namespace Tms.Api.Legacy;

public class LegacyEnrollmentService
{
    private readonly Dictionary<string, EnrollmentRecord> _store = new();
    private readonly ILogger<LegacyEnrollmentService> _logger;

    public LegacyEnrollmentService(
        ILogger<LegacyEnrollmentService> logger)
    {
        _logger = logger;
    }


    public Task<EnrollmentRecord> EnrollAsync(
        string studentId,
        string courseCode)
    {
        var id = Guid.NewGuid()
            .ToString("N")[..8];


        var existing = _store.Values
            .FirstOrDefault(e =>
                e.StudentId == studentId &&
                e.CourseCode == courseCode);


        if (existing is not null)
        {
            _logger.LogWarning(
                "Duplicate enrollment attempt. Student {StudentId} already enrolled in {CourseCode}. Enrollment {EnrollmentId}",
                studentId,
                courseCode,
                existing.Id);

            return Task.FromResult(existing);
        }


        var record = new EnrollmentRecord(
            id,
            studentId,
            courseCode,
            DateTime.UtcNow);


        _store[id] = record;


        _logger.LogInformation(
            "Enrolled {StudentId} in {CourseCode}. Enrollment {EnrollmentId}",
            studentId,
            courseCode,
            id);


        return Task.FromResult(record);
    }



    public Task<EnrollmentRecord?> GetByIdAsync(string id)
    {
        _store.TryGetValue(id, out var record);


        if (record is null)
        {
            _logger.LogWarning(
                "Enrollment {EnrollmentId} not found",
                id);
        }


        return Task.FromResult(record);
    }



    public Task<IReadOnlyList<EnrollmentRecord>> GetAllAsync()
    {
        IReadOnlyList<EnrollmentRecord> all =
            _store.Values.ToList();


        return Task.FromResult(all);
    }



    public Task<bool> DeleteAsync(string id)
    {
        var removed = _store.Remove(id);


        if (removed)
        {
            _logger.LogInformation(
                "Deleted enrollment {EnrollmentId}",
                id);
        }
        else
        {
            _logger.LogWarning(
                "Delete failed. Enrollment {EnrollmentId} not found",
                id);
        }


        return Task.FromResult(removed);
    }
}



public record EnrollmentRecord(
    string Id,
    string StudentId,
    string CourseCode,
    DateTime EnrolledAt);