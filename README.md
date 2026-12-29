# Predictive Maintenance API

An ASP.NET Core Web API (.NET 10) with two machine learning features:

- **Motor failure prediction** from sensor data (ML.NET), trained on a small demo dataset
- **Package damage detection** from images (YOLO11n with ONNX Runtime)

It also includes JWT login with ASP.NET Core Identity.

## Tech Stack

.NET 10, ML.NET, ONNX Runtime, SkiaSharp, Entity Framework Core, Oracle, Swagger

## Run It

1. Set your Oracle connection string and JWT secret in `appsettings.json`.
2. Apply the EF Core migrations.
3. On the first run, uncomment the `MotorModelTrainer` lines in `Program.cs` to train the motor model.
4. Start the API and open `/swagger`.
