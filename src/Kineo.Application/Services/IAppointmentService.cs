using Kineo.Application.DTOs.Appointments;

namespace Kineo.Application.Services;

public interface IAppointmentService
{
    Task<IReadOnlyList<AppointmentDto>> GetMineAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<AppointmentDto?> CreateAsync(Guid patientUserId, CreateAppointmentRequest request, CancellationToken cancellationToken = default);
}
