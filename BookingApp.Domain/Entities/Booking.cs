using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.Entities
{
    public class Booking
    {
        public Guid Id { get; private set; }
        public Guid ResourceId { get; private set; }
        public DateTime StartTime { get; private set; }
        public DateTime EndTime { get; private set; }
        public bool IsCancelled { get; private set; }

        private Booking() { } // For EF Core

        public Booking(Guid resourceId, DateTime startTime, DateTime endTime)
        {
            if (startTime < DateTime.UtcNow)
                throw new ArgumentException("Cannot book in the past.");

            if (endTime <= startTime)
                throw new ArgumentException("End time must be after start time.");

            Id = Guid.NewGuid();
            ResourceId = resourceId;
            StartTime = startTime;
            EndTime = endTime;
            IsCancelled = false;
        }
        public void Cancel()
        {
            if (StartTime <= DateTime.UtcNow)
                throw new InvalidOperationException("Cannot cancel past or ongoing bookings.");

            IsCancelled = true;
        }
        // اضافه کردن این خط برای کنترل همزمانی
        public byte[] RowVersion { get; private set; }
    }


}
