using MyRest.Application.Models.Employees;
using MyRest.Application.Models.Managers;
using MyRest.Application.Models.Results;

namespace MyRest.Application.Services.Abstractions;

public interface IPeopleService
{
    Task<EmployeeResponse[]> GetEmployeesAsync(CancellationToken ct);

    Task<OperationResult<EmployeeResponse>> GetEmployeeAsync(
        Guid employeeId, CancellationToken ct);

    Task<OperationResult<ManagerResponse>> CreateManagerAsync(
        CreateManagerModel model, CancellationToken ct);

    Task<OperationResult<EmployeeResponse>> HireAsync(
        Guid managerId, HireEmployeeModel model, CancellationToken ct);

    Task<OperationResult<EmployeeResponse>> FireAsync(
        Guid managerId, Guid employeeId, CancellationToken ct);
}