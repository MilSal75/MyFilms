using MyRest.Application.Models.Results;
using MyRest.Application.Models.Vacations;

namespace MyRest.Application.Services.Abstractions;

public interface IEmployeeVacationsService
{
    Task<OperationResult<CreatedVacationResponse>> RequestAsync(
        Guid employeeId, CreateVacationModel model, CancellationToken ct);

    Task<OperationResult<VacationDecisionResponse>> ApproveAsync(
        Guid employeeId, Guid vacationId, VacationDecisionModel model, CancellationToken ct);

    Task<OperationResult<VacationDecisionResponse>> RejectAsync(
        Guid employeeId, Guid vacationId, VacationDecisionModel model, CancellationToken ct);
}