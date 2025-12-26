namespace BookingApp.Domain.Exceptions;

// ۱. نام کلاس اصلی نباید با فضای نام یکی باشد تا تداخل ایجاد نشود
public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message) { }
}

// ۲. این کلاس را از حالت تو در تو خارج کنید
public class BookingOverlapException : DomainException
{
    public BookingOverlapException()
        : base("The resource is already reserved for the requested time slot.") { }
}