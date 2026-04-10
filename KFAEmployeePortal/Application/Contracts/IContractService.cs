using KFAEmployeePortal.Domain.Contracts;

namespace KFAEmployeePortal.Application.Contracts;

public interface IContractService
{
    Task<IReadOnlyList<EmploymentContract>> ListAllAsync(CancellationToken cancellationToken = default);
    Task<EmploymentContract> CreateAsync(ContractCreateRequest request, CancellationToken cancellationToken = default);
}

