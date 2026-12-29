
using Microsoft.AspNetCore.Mvc;
using PredictiveMaintenanceAPI.Services;

namespace PredictiveMaintenanceAPI.Controllers
{
    [Route("api/packageInspection")]
    [ApiController]
    public class PackageInspectionAPIController : ControllerBase
    {
        private readonly PackageInspectionService _inspectionService;

        public PackageInspectionAPIController(
            PackageInspectionService inspectionService)
        {
            _inspectionService = inspectionService;
        }

        [HttpPost("detectDamage")]
        public IActionResult DetectDamage(IFormFile image)
        {
            if (image == null || image.Length == 0)
            {
                return BadRequest("Please upload a valid package image.");
            }

            using var imageStream = image.OpenReadStream();

            var prediction = _inspectionService.Predict(imageStream);

            return Ok(prediction);
        }
    }
}
