
namespace BookingApp.Application.DTOs;
public record BookingResponse(
    Guid Id,
    Guid ResourceId,
    DateTime StartTime,
    DateTime EndTime,
    bool IsCancelled);