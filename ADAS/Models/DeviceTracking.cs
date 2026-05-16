using System;
using System.ComponentModel.DataAnnotations;

namespace ADAS.Models
{
    public class DeviceTracking
    {
        [Key]
        public int Id { get; set; }

        // Vehicle Number
        public string VehicleNo { get; set; }

        // Camera Name
        public string CameraName { get; set; }

        // Event Type
        public string EventType { get; set; }

        // Violation Type
        public string ViolationType { get; set; }

        // Distance Travelled
        public double DistanceTravelled { get; set; }

        // Speed
        public double Speed { get; set; }

        // Status
        public string Status { get; set; }

        // Date Time
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
