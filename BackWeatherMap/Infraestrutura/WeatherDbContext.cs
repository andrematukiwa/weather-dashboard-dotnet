using BackWeatherMap.Models;
using Microsoft.EntityFrameworkCore;

namespace BackWeatherMap.Infraestrutura
{
    public class WeatherDbContext : DbContext
    {
        public WeatherDbContext(DbContextOptions<WeatherDbContext> options)
            : base(options)
        {
        }

        public DbSet<WeatherHistory> WeatherHistories { get; set; }
    }
}
