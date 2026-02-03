using System;

namespace BackWeatherMap.ValueObjects
{
    public class WeatherFilterVO
    {
        public DateTime? DataInicial { get; set; }
        public DateTime? DataFinal { get; set; }
        public string Cidade { get; set; }
    }
}
