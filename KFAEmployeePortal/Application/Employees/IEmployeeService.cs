using KFAEmployeePortal.Domain.Employees;

namespace KFAEmployeePortal.Application.Employees;

public interface IEmployeeService
{
    Task<IReadOnlyList<Employee>> SearchAsync(EmployeeSearchQuery query, CancellationToken cancellationToken = default);
    Task<Employee?> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Employee> CreateAsync(EmployeeCreateRequest request, CancellationToken cancellationToken = default);
    Task<Employee> UpdateAsync(EmployeeUpdateRequest request, CancellationToken cancellationToken = default);
}

