using BackWeatherMap.ValueObjects;
using System.Collections.Generic;

namespace BackWeatherMap.Interface
{
    public interface IWeatherBO
    {
        ResultadoVO<WeatherVO> GetCurrentWeather(string city);
        ResultadoVO<List<WeatherVO>> GetHistory(WeatherFilterVO filter);
        ResultadoVO<DashboardVO> GetDashboard(string city);
    }
}
