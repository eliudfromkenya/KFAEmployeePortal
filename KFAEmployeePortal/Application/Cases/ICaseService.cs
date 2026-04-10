using KFAEmployeePortal.Domain.Cases;

namespace KFAEmployeePortal.Application.Cases;

public interface ICaseService
{
    Task<IReadOnlyList<DisciplinaryCase>> ListAllAsync(CancellationToken cancellationToken = default);
    Task<DisciplinaryCase> CreateAsync(CaseCreateRequest request, CancellationToken cancellationToken = default);
    Task CloseAsync(Guid id, CancellationToken cancellationToken = default);
}

