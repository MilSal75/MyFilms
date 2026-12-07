using MyRest.Application.Models.Shifts;
using MyRest.Application.Models.Vacations;
using MyRest.Domain.Entities;
using MyRest.Domain.ValueObjects;

namespace MyRest.Application.Services.Mapping;

public static class ShiftsAndVacationsMapping
{
    public static Shift ToDomainShift(this CreateShiftModel model, Manager manager) =>
        new(manager, model.ShiftDate.UtcDateTime, new ShiftDuration(model.DurationHours));

    public static ShiftResponse ToShiftResponse(this Shift shift, Guid managerId) =>
        new(shift.Id, managerId, shift.ShiftDate, shift.Duration.Value);

    public static AssignmentResponse ToAssignmentResponse(
        this ShiftAssignment assignment, Guid shiftId, Guid employeeId) =>
        new(assignment.Id, shiftId, employeeId, assignment.Status.ToString());

    public static EmployeeShiftResponse ToEmployeeShiftResponse(this ShiftAssignment assignment) =>
        new(assignment.Id, assignment.Shift.Id, assignment.Shift.ShiftDate,
            assignment.Shift.Duration.Value, assignment.Status.ToString());

    public static ShiftColleagueResponse ToShiftColleagueResponse(this Employee employee) =>
        new(employee.Id, employee.FirstName.Value, employee.LastName.Value);

    public static CreatedVacationResponse ToCreatedVacationResponse(this Vacation vacation) =>
        new(vacation.Id, vacation.Employee.Id, vacation.StartDate, vacation.EndDate,
            vacation.Status.ToString());

    public static VacationDecisionResponse ToVacationDecisionResponse(this Vacation vacation) =>
        new(vacation.Id, vacation.Employee.Id, vacation.StartDate, vacation.EndDate,
            vacation.Status.ToString(), vacation.Employee.LastVacationDate);

    public static ManagerVacationItem ToManagerVacationItem(this Vacation vacation) =>
        new(vacation.Id, vacation.Employee.Id, vacation.Employee.FirstName.Value,
            vacation.Employee.LastName.Value, vacation.StartDate, vacation.EndDate,
            vacation.Status.ToString());
}