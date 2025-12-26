using BookingApp.Application.Interfaces;
using BookingApp.Application.Services;
using BookingApp.Infrastructure;
using FluentValidation;
using FluentValidation.AspNetCore;
using BookingApp.Application.Validators;
using BookingApp.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// --- ۱. ثبت سرویس‌ها (Dependency Injection) ---

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ثبت لایه Infrastructure (دیتابیس و تنظیمات EF Core)
builder.Services.AddInfrastructure(builder.Configuration);

// ثبت سرویس‌های لایه Application
builder.Services.AddScoped<IBookingService, BookingService>();

// تنظیمات FluentValidation برای اعتبارسنجی خودکار ورودی‌ها
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<CreateBookingRequestValidator>();

var app = builder.Build();

// --- ۲. تنظیمات خط لوله درخواست (Middleware Pipeline) ---

// قرار دادن مدیریت خطا در بالاترین سطح برای گرفتن تمام استثناهای احتمالی
app.UseMiddleware<ExceptionHandlingMiddleware>();

// تنظیمات محیط توسعه و Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ترتیب Authorization قبل از MapControllers الزامی است
app.UseAuthorization();

app.MapControllers();

// اجرای نهایی برنامه
app.Run();