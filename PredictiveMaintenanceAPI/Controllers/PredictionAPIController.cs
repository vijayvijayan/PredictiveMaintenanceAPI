using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PredictiveMaintenanceAPI.Models;
using PredictiveMaintenanceAPI.Service.IService;
using PredictiveMaintenanceAPI.Services;
//using PredictiveMaintenanceDataAccess.Data;
//using PredictiveMaintenanceModels;
using PredictiveMaintenanceModels.Dto;
using System;

namespace PredictiveMaintenanceAPI.Controllers
{
    [Route("api/prediction")]
    [ApiController]
    public class PredictionAPIController : ControllerBase
    {
        private readonly MotorPredictionService _predictionService;

        public PredictionAPIController(MotorPredictionService predictionService)
        {
            _predictionService = predictionService;
        }

        [HttpPost("predictMotorFailure")]
        public IActionResult PredictMotorFailure(
            [FromBody] MotorPredictionRequestDto request)
        {
            var motorData = new MotorData
            {
                Temperature = (float)request.Temperature,
                Vibration = (float)request.Vibration,
                MotorSpeed = request.MotorSpeed,
                OperatingHours = request.OperatingHours
            };

            var prediction = _predictionService.Predict(motorData);

            return Ok(new
            {
                PredictedFailure = prediction.PredictedFailure,
                Score = prediction.Score
            });
        }
    }
}
