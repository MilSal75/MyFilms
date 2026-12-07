using MyRest.Application.Models.Employees;
using MyRest.Application.Models.Managers;
using MyRest.Application.Models.Results;
using MyRest.Application.Services.Abstractions;
using MyRest.Application.Services.Mapping;
using MyRest.Domain.Repositories.Abstractions;
using MyRest.Domain.ValueObjects.Validators;
using static MyRest.Application.Models.Results.OperationError;

namespace MyRest.Application.Services;

public class PeopleService(
    IManagerRepository managers, IEmployeeRepository employees, IWorkflowStore store) : IPeopleService
{
    public async Task<EmployeeResponse[]> GetEmployeesAsync(CancellationToken ct)
    {
        var items = await employees.GetAllAsync(ct);
        return items.Select(employee => employee.ToEmployeeResponse()).ToArray();
    }

    public async Task<OperationResult<EmployeeResponse>> GetEmployeeAsync(Guid employeeId, CancellationToken ct)
    {
        var employee = await employees.GetByIdAsync(employeeId, ct);
        if (employee is null)
            return OperationResult<EmployeeResponse>.Failure(NotFound, "Сотрудник не найден.");

        return OperationResult<EmployeeResponse>.Success(employee.ToEmployeeResponse());
    }

    public async Task<OperationResult<ManagerResponse>> CreateManagerAsync(
        CreateManagerModel model, CancellationToken ct)
    {
        if (!IsValidPersonData(model.FirstName, model.LastName, model.Phone))
            return OperationResult<ManagerResponse>.Failure(BadRequest, "Проверьте имя, фамилию и телефон.");

        var manager = model.ToDomainManager();
        await managers.AddAsync(manager, ct);

        return OperationResult<ManagerResponse>.Success(manager.ToManagerResponse());
    }

    public async Task<OperationResult<EmployeeResponse>> HireAsync(
        Guid managerId, HireEmployeeModel model, CancellationToken ct)
    {
        var manager = await managers.GetByIdAsync(managerId, ct);
        if (manager is null)
            return OperationResult<EmployeeResponse>.Failure(NotFound, "Менеджер не найден.");

        if (!IsValidPersonData(model.FirstName, model.LastName, model.Phone))
            return OperationResult<EmployeeResponse>.Failure(BadRequest, "Проверьте имя, фамилию и телефон.");

        var (firstName, lastName, phone) = model.ToDomainValues();
        var employee = manager.HireEmployee(firstName, lastName, phone);
        await employees.AddAsync(employee, ct);
        return OperationResult<EmployeeResponse>.Success(employee.ToEmployeeResponse());
    }

    public Task<OperationResult<EmployeeResponse>> FireAsync(Guid managerId, Guid employeeId, CancellationToken ct)
    {
        return store.WriteAsync(async () =>
        {
            var manager = await managers.GetByIdAsync(managerId, ct);
            if (manager is null)
                return OperationResult<EmployeeResponse>.Failure(NotFound, "Менеджер не найден.");

            var employee = await employees.GetByIdAsync(employeeId, ct);
            if (employee is null)
                return OperationResult<EmployeeResponse>.Failure(NotFound, "Сотрудник не найден.");

            if (employee.ManagerId != managerId)
                return OperationResult<EmployeeResponse>.Failure(Forbidden,
                    $"Сотрудник {employee.FirstName.Value} не принадлежит менеджеру {manager.FirstName.Value}");

            if (!manager.FireEmployee(employee))
                return OperationResult<EmployeeResponse>.Failure(Conflict, "Сотрудник уже уволен.");

            return OperationResult<EmployeeResponse>.Success(employee.ToEmployeeResponse());
        }, ct);
    }

    private static bool IsValidPersonData(string firstName, string lastName, string phone)
    {
        return IsValidText(firstName, PersonNameValidator.MIN_LENGTH, PersonNameValidator.MAX_LENGTH)
            && IsValidText(lastName, PersonNameValidator.MIN_LENGTH, PersonNameValidator.MAX_LENGTH)
            && IsValidText(phone, PhoneNumberValidator.MIN_LENGTH, PhoneNumberValidator.MAX_LENGTH);
    }

    private static bool IsValidText(string value, int minLength, int maxLength) =>
        !string.IsNullOrWhiteSpace(value) && value.Length >= minLength && value.Length <= maxLength;
}