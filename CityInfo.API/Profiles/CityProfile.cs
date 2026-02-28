using AutoMapper;

namespace CityInfo.API.Profiles
{
    public class CityProfile : Profile
    {
        public CityProfile()
        {
            CreateMap<Entities.City, Models.CityWithoutPoIDto>();
            CreateMap<Entities.City, Models.CityDto>();
            CreateMap<Entities.PointOfInterest, Models.PoIDto>();
            CreateMap<Models.PoIForCreationDto, Entities.PointOfInterest>();
        }
    }
}
