using BookingApp.Application.DTOs;
using BookingApp.Application.Interfaces;
using BookingApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.Application.Services;

public class BookingService : IBookingService
{
    private readonly IApplicationDbContext _context;

    public BookingService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> CreateBookingAsync(CreateBookingRequest request)
    {
        // 1. Check for overlapping bookings (Business Rule)
        var hasOverlap = await _context.Bookings.AnyAsync(b =>
            b.ResourceId == request.ResourceId &&
            !b.IsCancelled &&
            b.StartTime < request.EndTime &&
            b.EndTime > request.StartTime);

        if (hasOverlap)
            throw new InvalidOperationException("این منبع در زمان انتخاب شده قبلاً رزرو شده است.");

        // 2. Map DTO to Domain Entity
        var booking = new Booking(
            request.ResourceId,
            request.StartTime,
            request.EndTime
        );

        // 3. Persist to Database
        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return booking.Id;
    }

    public async Task CancelBookingAsync(Guid id)
    {
        var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == id);

        // ۱. اگر وجود نداشت، کاری نکن (Idempotent)
        if (booking == null) return;

        // ۲. اگر قبلاً لغو شده، کاری نکن (Idempotent)
        if (booking.IsCancelled) return;

        // ۳. چک کردن قانون بیزنس (فقط آینده قابل لغو است)
        if (booking.StartTime <= DateTime.UtcNow)
            throw new InvalidOperationException("تنها رزروهایی که در آینده هستند قابل لغو می‌باشند.");

        booking.Cancel();
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<BookingResponse>> GetBookingsAsync(
        Guid? resourceId,
        DateTime? from,
        DateTime? to,
        int page,
        int size)
    {
        var query = _context.Bookings.AsQueryable();

        if (resourceId.HasValue)
            query = query.Where(x => x.ResourceId == resourceId);

        if (from.HasValue)
            query = query.Where(x => x.StartTime >= from);

        if (to.HasValue)
            query = query.Where(x => x.EndTime <= to);

        return await query
            .Skip((page - 1) * size)
            .Take(size)
            .Select(b => new BookingResponse(
                b.Id,
                b.ResourceId,
                b.StartTime,
                b.EndTime,
                b.IsCancelled))
            .ToListAsync();
    }
}