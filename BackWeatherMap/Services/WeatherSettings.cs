using System.Collections.Generic;

namespace BackWeatherMap.Services
{
    public class WeatherSettings
    {
        public int IntervalMinutes { get; set; } = 15;
        public List<string> Capitals { get; set; } = new();
    }
}
