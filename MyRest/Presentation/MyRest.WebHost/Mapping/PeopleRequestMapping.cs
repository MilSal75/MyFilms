using MyRest.Application.Models.Employees;
using MyRest.Application.Models.Managers;
using MyRest.WebHost.Requests.Employees;
using MyRest.WebHost.Requests.Managers;

namespace MyRest.WebHost.Mapping;

public static class PeopleRequestMapping
{
    public static CreateManagerModel ToModel(this CreateManagerRequest request) =>
        new(request.FirstName, request.LastName, request.Phone);

    public static HireEmployeeModel ToModel(this HireEmployeeRequest request) =>
        new(request.FirstName, request.LastName, request.Phone);
}