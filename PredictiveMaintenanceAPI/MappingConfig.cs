using AutoMapper;
using PredictiveMaintenanceModels;
using PredictiveMaintenanceModels.Dto;



namespace PredictiveMaintenanceAPI
{
    public class MappingConfig
    {
        public static MapperConfiguration RegisterMaps()
        {
            var mappingConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<ApplicationUser, ApplicationUserDto>().ReverseMap();
         
            });
            return mappingConfig;
        }
    }
}
