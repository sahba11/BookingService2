namespace BookingApp.Application.DTOs;

public record CreateBookingRequest(
    Guid ResourceId,
    DateTime StartTime,
    DateTime EndTime);