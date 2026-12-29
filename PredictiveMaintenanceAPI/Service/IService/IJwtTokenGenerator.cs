using PredictiveMaintenanceModels;

namespace PredictiveMaintenanceAPI.Service.IService
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(ApplicationUser applicationUser,IEnumerable<string> roles);
    }
}
