using Microsoft.ML;
using PredictiveMaintenanceAPI.Models;

namespace PredictiveMaintenanceAPI.ML
{
    public class MotorModelTrainer
    {
        public void TrainModel()
        {
            var mlContext = new MLContext(seed: 42);

            string dataPath = Path.Combine(
                AppContext.BaseDirectory,
                "MLData",
                "motor-training-data.csv"
            );

            // Load training data
            IDataView dataView = mlContext.Data.LoadFromTextFile<MotorData>(
                path: dataPath,
                hasHeader: true,
                separatorChar: ','
            );

            // Split data into training and testing sets
            var splitData = mlContext.Data.TrainTestSplit(
                dataView,
                testFraction: 0.2
            );

            // Define the ML pipeline
            var pipeline = mlContext.Transforms.Concatenate(
                    "Features",
                    nameof(MotorData.Temperature),
                    nameof(MotorData.Vibration),
                    nameof(MotorData.MotorSpeed),
                    nameof(MotorData.OperatingHours)
                )
                .Append(mlContext.BinaryClassification.Trainers.FastForest(
                    labelColumnName: nameof(MotorData.Failure),
                    featureColumnName: "Features",
                    minimumExampleCountPerLeaf: 1
                ));

            // Train the model
            var model = pipeline.Fit(splitData.TrainSet);

            // Evaluate the model
            var predictions = model.Transform(splitData.TestSet);

            var metrics = mlContext.BinaryClassification.EvaluateNonCalibrated(predictions,labelColumnName: nameof(MotorData.Failure));

            Console.WriteLine($"Accuracy: {metrics.Accuracy:P2}");
            Console.WriteLine($"AUC: {metrics.AreaUnderRocCurve:P2}");
            Console.WriteLine($"F1 Score: {metrics.F1Score:P2}");

            // Save the trained model
            string modelPath = Path.Combine(
                AppContext.BaseDirectory,
                "MLData",
                "motor-model.zip"
            );

            mlContext.Model.Save(model, splitData.TrainSet.Schema, modelPath);

            Console.WriteLine($"Model saved to: {modelPath}");
        }
    }
}
