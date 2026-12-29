using Microsoft.ML.Data;

namespace PredictiveMaintenanceAPI.Models
{
    public class MotorPrediction
    {
        [ColumnName("PredictedLabel")]
        public bool PredictedFailure { get; set; }

        //public float Probability { get; set; }

        public float Score { get; set; }
    }
}
