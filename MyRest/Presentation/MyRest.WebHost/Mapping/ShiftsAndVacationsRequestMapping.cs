using MyRest.Application.Models.Shifts;
using MyRest.Application.Models.Vacations;
using MyRest.WebHost.Requests.Shifts;
using MyRest.WebHost.Requests.Vacations;

namespace MyRest.WebHost.Mapping;

public static class ShiftsAndVacationsRequestMapping
{
    public static CreateShiftModel ToModel(this CreateShiftRequest request) =>
        new(request.ShiftDate, request.DurationHours);

    public static CreateVacationModel ToModel(this CreateVacationRequest request) =>
        new(request.StartDate, request.EndDate);

    public static VacationDecisionModel ToModel(this VacationDecisionRequest request) =>
        new(request.ManagerId);
}