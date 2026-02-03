namespace FrontWeatherMap.ViewObjects;

public class DashboardVO
{
    public double TemperaturaMedia { get; set; }
    public double TemperaturaMaxima { get; set; }
    public double TemperaturaMinima { get; set; }
    public double UmidadeMedia { get; set; }

    public List<WeatherVO> UltimasLeituras { get; set; }
}
