using BackWeatherMap.ValueObjects;

namespace BackWeatherMap.Interface
{
    public interface IOpenWeatherService
    {
        WeatherVO GetCurrentWeather(string city);
    }
}
