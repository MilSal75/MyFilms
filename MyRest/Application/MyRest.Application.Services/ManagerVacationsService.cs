using MyRest.Application.Models.Vacations;
using MyRest.Application.Services.Abstractions;
using MyRest.Application.Services.Mapping;
using MyRest.Domain.Repositories.Abstractions;

namespace MyRest.Application.Services;

public class ManagerVacationsService(
    IManagerRepository managers, IVacationReadRepository vacations) : IManagerVacationsService
{
    public async Task<ManagerVacationItem[]?> GetAllAsync(
        Guid managerId, CancellationToken cancellationToken)
    {
        var manager = await managers.GetByIdAsync(managerId, cancellationToken);

        if (manager is null)
            return null;

        var items = await vacations.GetByManagerIdAsync(managerId, cancellationToken);
        return items.Select(vacation => vacation.ToManagerVacationItem()).ToArray();
    }
}