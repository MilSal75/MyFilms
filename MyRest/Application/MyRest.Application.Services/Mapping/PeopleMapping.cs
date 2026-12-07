using MyRest.Application.Models.Employees;
using MyRest.Application.Models.Managers;
using MyRest.Domain.Entities;
using MyRest.Domain.ValueObjects;

namespace MyRest.Application.Services.Mapping;

public static class PeopleMapping
{
    public static Manager ToDomainManager(this CreateManagerModel model) =>
        new(new PersonName(model.FirstName), new PersonName(model.LastName), new PhoneNumber(model.Phone));

    public static (PersonName FirstName, PersonName LastName, PhoneNumber Phone) ToDomainValues(
        this HireEmployeeModel model) =>
        (new PersonName(model.FirstName), new PersonName(model.LastName), new PhoneNumber(model.Phone));

    public static ManagerResponse ToManagerResponse(this Manager manager) =>
        new(manager.Id, manager.FirstName.Value, manager.LastName.Value);

    public static EmployeeResponse ToEmployeeResponse(this Employee employee) =>
        new(employee.Id, employee.FirstName.Value, employee.LastName.Value,
            employee.ManagerId, employee.Status.ToString());
}