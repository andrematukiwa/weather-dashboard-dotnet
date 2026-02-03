namespace FrontWeatherMap.ViewObjects;

public class ResultadoVO<T>
{
    public bool Sucesso { get; set; }
    public string Mensagem { get; set; }
    public T Dados { get; set; }
}
