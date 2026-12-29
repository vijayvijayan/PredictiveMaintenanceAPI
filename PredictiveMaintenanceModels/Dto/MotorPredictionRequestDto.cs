using System.ComponentModel.DataAnnotations;

namespace PredictiveMaintenanceModels.Dto
{
    public class MotorPredictionRequestDto
    {
        public double Temperature { get; set; }

        public double Vibration { get; set; }

        public int MotorSpeed { get; set; }

        public int OperatingHours { get; set; }
    }
}
