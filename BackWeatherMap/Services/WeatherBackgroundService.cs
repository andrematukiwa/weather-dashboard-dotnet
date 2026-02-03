using BackWeatherMap.Interface;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BackWeatherMap.Services
{
    public class WeatherBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly WeatherSettings _settings;

        public WeatherBackgroundService(IServiceProvider serviceProvider, IOptions<WeatherSettings> options)
        {
            _serviceProvider = serviceProvider;
            _settings = options.Value ?? new WeatherSettings();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var interval = TimeSpan.FromMinutes(_settings.IntervalMinutes <= 0 ? 15 : _settings.IntervalMinutes);
            var cities = (_settings.Capitals ?? Enumerable.Empty<string>())
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Select(c => c.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (cities.Count == 0)
            {
                cities.Add("Curitiba");
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var weatherBO = scope.ServiceProvider.GetRequiredService<IWeatherBO>();

                    foreach (var city in cities)
                    {
                        if (stoppingToken.IsCancellationRequested) break;
                        weatherBO.GetCurrentWeather(city);
                    }
                }

                await Task.Delay(interval, stoppingToken);
            }
        }
    }
}
