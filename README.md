# Predictive Maintenance API

An ASP.NET Core Web API (.NET 10) that combines two machine learning tasks for industrial use:

- **Motor failure prediction** from sensor readings, using ML.NET (FastForest binary classification)
- **Package damage detection** from images, using a YOLO11n model run with ONNX Runtime

It also includes login with ASP.NET Core Identity and JWT token generation.

## Tech Stack

- .NET 10, ASP.NET Core Web API
- ML.NET 5, ONNX Runtime, SkiaSharp
- Entity Framework Core 9 with Oracle Database
- ASP.NET Core Identity, JWT
- AutoMapper, Swagger (Swashbuckle)

## Project Structure

| Project | Contents |
|---|---|
| `PredictiveMaintenanceAPI` | Controllers, services, ML code, middleware |
| `PredictiveMaintenanceDataAccess` | `DbContext` and EF Core migrations |
| `PredictiveMaintenanceModels` | Entities and DTOs |
| `PredictiveMaintenanceUtility` | Shared constants |

## API Endpoints

| Method | Route | Description |
|---|---|---|
| POST | `/api/prediction/predictMotorFailure` | Predicts motor failure from sensor data |
| POST | `/api/packageInspection/detectDamage` | Detects damaged packages in an uploaded image |
| POST | `/api/auth/login` | Returns user details and a JWT |
| GET | `/api/auth/GetApplicationUsers` | Lists users |
| GET | `/api/auth/GetApplicationUsers/{id}` | Returns one user |

The endpoints do not currently require authentication.

### Motor failure prediction

Request:

```json
{
  "temperature": 85,
  "vibration": 7.8,
  "motorSpeed": 1300,
  "operatingHours": 4500
}
```

The response contains `predictedFailure` (true/false) and `score` (the raw model score, not a probability).

### Package damage detection

Send `multipart/form-data` with an image in the `image` field. The response contains:

- `isDamaged`: whether any damaged package was found
- `confidence`: the highest detection confidence
- `detections`: class (`Damaged` or `Normal`), confidence and bounding box for each result

The image is letterboxed to 640×640, and overlapping boxes are removed with non-maximum suppression.

## Getting Started

### Prerequisites

- .NET 10 SDK
- Oracle Database (for example Oracle Database Free)
- Windows (only the Windows SkiaSharp native package is referenced)

### Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/vijayvijayan/PredictiveMaintenanceAPI.git
   cd PredictiveMaintenanceAPI
   ```

2. In `PredictiveMaintenanceAPI/appsettings.json`, set your Oracle connection string and your own JWT secret.

3. Create the database tables:

   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef database update --project PredictiveMaintenanceDataAccess --startup-project PredictiveMaintenanceAPI
   ```

4. Train the motor model (first run only). The trained `motor-model.zip` is not in the repository. Uncomment these lines in `Program.cs`, run the app once, then comment them out again:

   ```csharp
   var trainer = new PredictiveMaintenanceAPI.ML.MotorModelTrainer();
   trainer.TrainModel();
   ```

5. Run the API:

   ```bash
   dotnet run --project PredictiveMaintenanceAPI
   ```

6. Open Swagger at `http://localhost:5048/swagger`.

There is no registration endpoint or seeded user yet, so login needs a user created through Identity's `UserManager`.

## Limitations

- The motor training data is a small demo set of 16 rows, so predictions are for illustration only.

## Planned Improvements

- User registration and role assignment endpoints
- Protect endpoints with `[Authorize]`
- A larger motor dataset
- Unit tests
