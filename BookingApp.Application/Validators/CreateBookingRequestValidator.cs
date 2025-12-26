using FluentValidation;
using BookingApp.Application.DTOs;

namespace BookingApp.Application.Validators;

public class CreateBookingRequestValidator : AbstractValidator<CreateBookingRequest>
{
    public CreateBookingRequestValidator()
    {
        RuleFor(x => x.ResourceId)
            .NotEmpty().WithMessage("شناسه منبع الزامی است.");

        RuleFor(x => x.StartTime)
            .GreaterThan(DateTime.UtcNow).WithMessage("زمان شروع نباید در گذشته باشد.");

        RuleFor(x => x.EndTime)
            .NotEmpty().WithMessage("زمان پایان الزامی است.")
            .GreaterThan(x => x.StartTime).WithMessage("زمان پایان باید بعد از زمان شروع باشد.");
    }
}