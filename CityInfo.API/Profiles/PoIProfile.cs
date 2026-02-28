using AutoMapper;

namespace CityInfo.API.Profiles
{
    public class PoIProfile : Profile
    {
        public PoIProfile()
        {
            CreateMap<Entities.PointOfInterest, Models.PoIDto>();
            CreateMap<Models.PoIForCreationDto, Entities.PointOfInterest>();
            CreateMap<Models.PoIforUpdateDto, Entities.PointOfInterest>();
            CreateMap<Entities.PointOfInterest, Models.PoIforUpdateDto>();
        }
    }
}
