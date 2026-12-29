using PredictiveMaintenanceModels.Dto;

namespace PredictiveMaintenanceAPI.Service.IService
{
    public interface IAuthService
    {
       
        Task<LoginResponseDto> Login(LoginRequestDto loginRequestDto);
        Task<bool> AssignRole(string email,string roleName);
    }
}
