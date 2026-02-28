using Microsoft.EntityFrameworkCore;
using CityInfo.API.Entities;

namespace CityInfo.API.DbContexts
{
    public class CityInfoContext : DbContext
    {
        public DbSet<City> Cities { get; set; }
        public DbSet<PointOfInterest> PointOfInterests { get; set; }
        public CityInfoContext(DbContextOptions<CityInfoContext> options)
           : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<City>()
                .HasData(
                    new City("New York City")
                    {
                        Id = 1,
                        Description = "The Big Apple"
                    },
                    new City("Antwerp")
                    {
                        Id = 2,
                        Description = "The one with the Rubens"
                    },
                    new City("Paris")
                    {
                        Id = 3,
                        Description = "The one with the Eiffel Tower"
                    });
             modelBuilder.Entity<PointOfInterest>()
                .HasData(
                    new PointOfInterest("Central Park")
                    {
                        Id = 1,
                        CityId = 1,
                        Description = "The most visited urban park in the United States."
                    },
                    new PointOfInterest("Empire State Building")
                    {
                        Id = 2,
                        CityId = 1,
                        Description = "A 102-story Art Deco skyscraper in Midtown Manhattan."
                    },
                    new PointOfInterest("Louvre Museum")
                    {
                        Id = 3,
                        CityId = 2,
                        Description = "The world's largest art museum and a historic monument in Paris."
                    },
                    new PointOfInterest("Notre Dame Cathedral")
                    {
                        Id = 4,
                        CityId = 2,
                        Description = "A medieval Catholic cathedral on the Île de la Cité in Paris."
                    },
                    new PointOfInterest("Eiffel Tower")
                    {
                        Id = 5,
                        CityId = 3,
                        Description = "A wrought-iron lattice tower on the Champ de Mars in Paris."
                    },
                    new PointOfInterest("The Louvre")
                    {
                        Id = 6,
                        CityId = 3,
                        Description = "The world's largest art museum and a historic monument in Paris."
                    }
                    );
            base.OnModelCreating(modelBuilder);

        }

    }
}
