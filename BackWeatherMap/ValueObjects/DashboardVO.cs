using System.Collections.Generic;

namespace BackWeatherMap.ValueObjects
{
    public class DashboardVO
    {
        public decimal TemperaturaMedia { get; set; }
        public decimal TemperaturaMaxima { get; set; }
        public decimal TemperaturaMinima { get; set; }
        public decimal UmidadeMedia { get; set; }
        public List<WeatherVO> UltimasLeituras { get; set; }
    }
}
