using BackWeatherMap.Interface;
using BackWeatherMap.ValueObjects;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;

namespace BackWeatherMap.Infraestrutura
{
    public class OpenWeatherService : IOpenWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public OpenWeatherService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public WeatherVO GetCurrentWeather(string city)
        {
            var baseUrl = _configuration["OpenWeather:BaseUrl"];
            var apiKey = _configuration["OpenWeather:ApiKey"];
            var units = _configuration["OpenWeather:Units"];
            var lang = _configuration["OpenWeather:Language"];

            var url = $"{baseUrl}weather?q={city}&appid={apiKey}&units={units}&lang={lang}";

            var response = _httpClient.GetFromJsonAsync<OpenWeatherResponse>(url).Result;

            if (response == null)
                return null;

            return new WeatherVO
            {
                Cidade = response.Name,
                Temperatura = response.Main.Temp,
                SensacaoTermica = response.Main.FeelsLike,
                Umidade = response.Main.Humidity,
                Descricao = response.Weather.FirstOrDefault()?.Description,
                DataConsulta = DateTime.Now
            };
        }
    }
}
