using BookingApp.Application.DTOs;
using BookingApp.Application.Services;
using BookingApp.Domain.Entities;
using BookingApp.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.ValueGeneration; // Required for BinaryValueGenerator

namespace BookingApp.UnitTests
{
    public class BookingServiceTests
    {
        private ApplicationDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new ApplicationDbContext(options);

            var entityType = context.Model.FindEntityType(typeof(Booking));
            var property = entityType?.FindProperty("RowVersion") as IMutableProperty;

            if (property != null)
            {
                property.IsNullable = true;
                property.IsConcurrencyToken = false;

                // CRITICAL: This is the part missing from your screenshot!
                // It tells the InMemory DB to generate a dummy byte array for new Bookings.
                property.SetValueGeneratorFactory((_, _) =>
                    new Microsoft.EntityFrameworkCore.ValueGeneration.BinaryValueGenerator());
            }

            return context;
        }
        private void SetRowVersion(ApplicationDbContext context, Booking booking)
        {
            // Using the Entry API is the safest way to set a Shadow Property
            context.Entry(booking).Property("RowVersion").CurrentValue = new byte[] { 0, 0, 0, 0, 0, 0, 0, 1 };
        }

        [Fact]
        public async Task CreateBooking_ShouldSucceed_WhenNoOverlap()
        {
            // Arrange
            var context = GetDbContext();
            var service = new BookingService(context);
            var resourceId = Guid.NewGuid();
            var request = new CreateBookingRequest(
                resourceId,
                DateTime.UtcNow.AddHours(1),
                DateTime.UtcNow.AddHours(2)
            );

            // Act
            var result = await service.CreateBookingAsync(request);

            // Assert
            result.Should().NotBeEmpty();
            var bookingInDb = await context.Bookings.FindAsync(result);
            bookingInDb.Should().NotBeNull();
            bookingInDb!.ResourceId.Should().Be(resourceId);
        }

        [Fact]
        public async Task CreateBooking_ShouldThrowException_WhenOverlapExists()
        {
            // Arrange
            var context = GetDbContext();
            var service = new BookingService(context);
            var resourceId = Guid.NewGuid();

            var existingBooking = new Booking(
                resourceId,
                DateTime.UtcNow.AddHours(10),
                DateTime.UtcNow.AddHours(12)
            );

            SetRowVersion(context, existingBooking);
            context.Bookings.Add(existingBooking);
            await context.SaveChangesAsync();

            var overlappingRequest = new CreateBookingRequest(
                resourceId,
                DateTime.UtcNow.AddHours(11),
                DateTime.UtcNow.AddHours(13)
            );

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.CreateBookingAsync(overlappingRequest));
        }

        [Fact]
        public async Task CancelBooking_ShouldSucceed_WhenBookingIsInFuture()
        {
            // Arrange
            var context = GetDbContext();
            var service = new BookingService(context);
            var booking = new Booking(
                Guid.NewGuid(),
                DateTime.UtcNow.AddDays(1),
                DateTime.UtcNow.AddDays(1).AddHours(2)
            );

            SetRowVersion(context, booking);
            context.Bookings.Add(booking);
            await context.SaveChangesAsync();

            // Act
            await service.CancelBookingAsync(booking.Id);

            // Assert
            var updatedBooking = await context.Bookings.FindAsync(booking.Id);
            updatedBooking!.IsCancelled.Should().BeTrue();
        }

        [Fact]
        public async Task CancelBooking_ShouldThrowException_WhenBookingIsInPast()
        {
            // Arrange
            var context = GetDbContext();
            var service = new BookingService(context);
            var booking = new Booking(
                Guid.NewGuid(),
                DateTime.UtcNow.AddDays(1),
                DateTime.UtcNow.AddDays(1).AddHours(1)
            );

            SetRowVersion(context, booking);
            context.Bookings.Add(booking);
            await context.SaveChangesAsync();

            // Use Reflection to force a past date (simulating old data)
            var dbEntry = await context.Bookings.FindAsync(booking.Id);
            var startTimeProp = typeof(Booking).GetProperty("StartTime");
            if (startTimeProp != null)
            {
                startTimeProp.SetValue(dbEntry, DateTime.UtcNow.AddHours(-5));
            }
            await context.SaveChangesAsync();

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.CancelBookingAsync(booking.Id));
        }
    }
}