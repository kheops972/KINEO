using Kineo.Domain.Entities;

namespace Kineo.Application.Abstractions.Repositories;

public interface IAppointmentReadRepository
{
    Task<IReadOnlyList<Appointment>> ListForPractitionerAsync(Guid practitionerProfileId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Appointment>> ListForPatientAsync(Guid patientProfileId, CancellationToken cancellationToken = default);
}
