using CityInfo.API.Models;

namespace CityInfo.API
{
    public class CityDataStore
    {
        public List<CityDto> Cities { get; set; }  

        public static CityDataStore Current { get; } = new CityDataStore();

        public CityDataStore()
        {
            Cities = new List<CityDto>()
            {
                new CityDto()
                {
                    Id = 1,
                    Name = "New York City",
                    Description = "The one with that big park.",
                    PoIDto = new List<PoIDto>()
                    {
                        new PoIDto()
                        {
                            Id = 1,
                            Name = "Central Park",
                            Description = "The most visited urban park in the United States."
                        },
                        new PoIDto()
                        {
                            Id = 2,
                            Name = "Empire State Building",
                            Description = "A 102-story skyscraper located in Midtown Manhattan."
                        }
                    }
                },
                new CityDto()
                {
                    Id = 2,
                    Name = "Los Angeles",
                    Description = "The one with that Hollywood sign.",
                    PoIDto = new List<PoIDto>()
                    {
                        new PoIDto()
                        {
                            Id = 3,
                            Name = "Hollywood Sign",
                            Description = "An American landmark and cultural icon overlooking Hollywood, Los Angeles."
                        },
                        new PoIDto()
                        {
                            Id = 4,
                            Name = "Griffith Observatory",
                            Description = "An icon of Los Angeles, sitting on the south-facing slope of Mount Hollywood in Griffith Park."
                        }
                    }
                },
                new CityDto()
                {
                    Id = 3,
                    Name = "Chicago",
                    Description = "The one with that deep dish pizza.",
                    PoIDto = new List<PoIDto>()
                    {
                        new PoIDto()
                        {
                            Id = 5,
                            Name = "Willis Tower",
                            Description = "A 110-story skyscraper in Chicago, Illinois."
                        },
                        new PoIDto()
                        {
                            Id = 6,
                            Name = "Millennium Park",
                            Description = "A public park located in the Loop community area of Chicago."
                        }
                    }
                }
            };
        }
    }
}
