using FrontWeatherMap.ViewObjects;

namespace FrontWeatherMap.Interface;

public interface IWeatherApi
{
    Task<ResultadoVO<DashboardVO>> GetDashboard(string cidade);
    Task<ResultadoVO<List<WeatherVO>>> GetHistory(WeatherFilterVO filter);
    Task<ResultadoVO<WeatherVO>> GetCurrent(string cidade);
}
