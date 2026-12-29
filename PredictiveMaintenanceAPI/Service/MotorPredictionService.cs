
using Microsoft.ML;
using PredictiveMaintenanceAPI.Models;

namespace PredictiveMaintenanceAPI.Services
{
    public class MotorPredictionService
    {
        private readonly MLContext _mlContext;
        private readonly ITransformer _model;
        private readonly PredictionEngine<MotorData, MotorPrediction> _predictionEngine;
        private readonly object _lock = new object();

        public MotorPredictionService()
        {
            _mlContext = new MLContext();

            string modelPath = Path.Combine(
                AppContext.BaseDirectory,
                "MLData",
                "motor-model.zip"
            );

            _model = _mlContext.Model.Load(modelPath, out var modelSchema);

            _predictionEngine = _mlContext.Model
                .CreatePredictionEngine<MotorData, MotorPrediction>(_model);
        }

        public MotorPrediction Predict(MotorData input)
        {
            lock (_lock)
            {
                return _predictionEngine.Predict(input);
            }
        }
    }
}
