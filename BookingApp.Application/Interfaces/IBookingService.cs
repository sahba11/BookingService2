using BookingApp.Application.DTOs;

namespace BookingApp.Application.Interfaces;

public interface IBookingService
{
    Task<Guid> CreateBookingAsync(CreateBookingRequest request);
    Task CancelBookingAsync(Guid id);
    Task<IEnumerable<BookingResponse>> GetBookingsAsync(
        Guid? resourceId,
        DateTime? from,
        DateTime? to,
        int page,
        int size);
}