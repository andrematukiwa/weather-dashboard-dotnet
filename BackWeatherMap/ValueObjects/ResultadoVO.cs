namespace BackWeatherMap.ValueObjects
{
    public class ResultadoVO<T>
    {
        public bool Sucesso { get; set; }
        public string Mensagem { get; set; }
        public T Dados { get; set; }

        public ResultadoVO() { }

        public ResultadoVO(bool sucesso, string mensagem, T dados = default)
        {
            Sucesso = sucesso;
            Mensagem = mensagem;
            Dados = dados;
        }
    }
}
