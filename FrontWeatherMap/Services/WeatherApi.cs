using FrontWeatherMap.Interface;
using FrontWeatherMap.ViewObjects;
using System.Net.Http.Json;

namespace FrontWeatherMap.Services;

public class WeatherApi : IWeatherApi
{
    private readonly HttpClient _http;

    public WeatherApi(HttpClient http)
    {
        _http = http;
    }

    public async Task<ResultadoVO<DashboardVO>> GetDashboard(string cidade)
    {
        var response = await _http.GetFromJsonAsync<ResultadoVO<DashboardVO>>($"api/weather/dashboard?city={Uri.EscapeDataString(cidade)}");
        return response ?? new ResultadoVO<DashboardVO> { Sucesso = false, Mensagem = "Sem resposta da API" };
    }

    public async Task<ResultadoVO<List<WeatherVO>>> GetHistory(WeatherFilterVO filter)
    {
        var httpResponse = await _http.PostAsJsonAsync("api/weather/history", filter);
        var response = await httpResponse.Content.ReadFromJsonAsync<ResultadoVO<List<WeatherVO>>>();
        return response ?? new ResultadoVO<List<WeatherVO>> { Sucesso = false, Mensagem = "Sem resposta da API" };
    }

    public async Task<ResultadoVO<WeatherVO>> GetCurrent(string cidade)
    {
        var response = await _http.GetFromJsonAsync<ResultadoVO<WeatherVO>>($"api/weather/current?city={Uri.EscapeDataString(cidade)}");
        return response ?? new ResultadoVO<WeatherVO> { Sucesso = false, Mensagem = "Sem resposta da API" };
    }
}
