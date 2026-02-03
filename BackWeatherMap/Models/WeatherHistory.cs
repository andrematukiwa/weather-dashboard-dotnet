using System;

namespace BackWeatherMap.Models
{
    public class WeatherHistory
    {
        public Guid Id { get; set; }
        public string Cidade { get; set; }
        public decimal Temperatura { get; set; }
        public decimal SensacaoTermica { get; set; }
        public int Umidade { get; set; }
        public string Descricao { get; set; }
        public DateTime DataConsulta { get; set; }
    }
}
