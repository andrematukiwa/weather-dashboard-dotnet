namespace FrontWeatherMap.ViewObjects;

public class WeatherVO
{
    public string Cidade { get; set; }
    public double Temperatura { get; set; }
    public double SensacaoTermica { get; set; }
    public int Umidade { get; set; }
    public string Descricao { get; set; }
    public DateTime DataConsulta { get; set; }
}
