using System;

namespace FrontWeatherMap.ViewObjects
{
    public class WeatherFilterVO
    {
        public DateTime? DataInicial { get; set; }
        public DateTime? DataFinal { get; set; }
        public string Cidade { get; set; }
    }
}
