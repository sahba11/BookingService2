using BookingApp.Application.DTOs;
using BookingApp.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookingApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookingRequest request)
    {
        // با حذف تعاریف تکراری از اینترفیس، این خط دیگر خطای Ambiguous Reference نمی‌دهد
        var id = await _bookingService.CreateBookingAsync(request);
        return CreatedAtAction(nameof(Get), new { resourceId = request.ResourceId }, id);
    }

    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] Guid? resourceId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int page = 1,
        [FromQuery] int size = 10)
    {
        var result = await _bookingService.GetBookingsAsync(resourceId, from, to, page, size);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        await _bookingService.CancelBookingAsync(id);
        return NoContent();
    }
}