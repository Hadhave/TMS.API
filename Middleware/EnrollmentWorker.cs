// public class EnrollmentWorker
// {
//    private readonly IServiceScopeFactory _scopeFactory;

//     public EnrollmentWorker(IServiceScopeFactory scopeFactory)
// {
//     _scopeFactory = scopeFactory;
// }

//    public void ProcessBatch()
// {
//     using var scope = _scopeFactory.CreateScope();

//     var service = scope.ServiceProvider
//         .GetRequiredService<IEnrollmentService>();

//     service.EnrollAsync("S001", "CS101")
//            .GetAwaiter()
//            .GetResult();
// }
// }



                           // module 6//


using Tms.Api.Dtos;
using Tms.Api.Services;

namespace Tms.Api.Services;

public class EnrollmentWorker
{
    private readonly IServiceScopeFactory _scopeFactory;

    public EnrollmentWorker(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task ProcessBatch()
    {
        using var scope = _scopeFactory.CreateScope();

        var service = scope.ServiceProvider
            .GetRequiredService<IEnrollmentService>();

        var request = new EnrollStudentRequest
        {
            StudentId = 1
        };

        await service.CreateAsync(
            courseId: 1,
            request,
            CancellationToken.None);
    }
}

