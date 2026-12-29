using Microsoft.ML.Data;

namespace PredictiveMaintenanceAPI.Models
{
    public class MotorData
    {
        [LoadColumn(0)]
        public float Temperature { get; set; }

        [LoadColumn(1)]
        public float Vibration { get; set; }

        [LoadColumn(2)]
        public float MotorSpeed { get; set; }

        [LoadColumn(3)]
        public float OperatingHours { get; set; }

        [LoadColumn(4)]
        public bool Failure { get; set; }
    }
}
