namespace MyRest.Application.Models.Shifts;

public record CreateShiftModel(DateTimeOffset ShiftDate, double DurationHours);