using BackWeatherMap.Infraestrutura;
using BackWeatherMap.Interface;
using BackWeatherMap.Models;
using BackWeatherMap.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BackWeatherMap.Business
{
    public class WeatherBO : IWeatherBO
    {
        private readonly IOpenWeatherService _openWeatherService;
        private readonly WeatherDbContext _context;

        public WeatherBO(IOpenWeatherService openWeatherService, WeatherDbContext context)
        {
            _openWeatherService = openWeatherService;
            _context = context;
        }

        public ResultadoVO<WeatherVO> GetCurrentWeather(string city)
        {
            try
            {
                var weather = _openWeatherService.GetCurrentWeather(city);

                var history = new WeatherHistory
                {
                    Id = Guid.NewGuid(),
                    Cidade = city,
                    Temperatura = weather.Temperatura,
                    SensacaoTermica = weather.SensacaoTermica,
                    Umidade = weather.Umidade,
                    Descricao = weather.Descricao,
                    DataConsulta = weather.DataConsulta
                };

                _context.WeatherHistories.Add(history);
                _context.SaveChanges();

                weather.Cidade = city;

                return new ResultadoVO<WeatherVO>
                {
                    Sucesso = true,
                    Mensagem = "Consulta realizada com sucesso",
                    Dados = weather
                };
            }
            catch (Exception ex)
            {
                return new ResultadoVO<WeatherVO>
                {
                    Sucesso = false,
                    Mensagem = ex.Message
                };
            }
        }

        public ResultadoVO<List<WeatherVO>> GetHistory(WeatherFilterVO filter)
        {
            try
            {
                var query = _context.WeatherHistories.AsQueryable();

                if (!string.IsNullOrWhiteSpace(filter.Cidade))
                {
                    var city = filter.Cidade.Trim();
                    query = query.Where(x => x.Cidade == city);
                }

                if (filter.DataInicial.HasValue)
                    query = query.Where(x => x.DataConsulta >= filter.DataInicial.Value);

                if (filter.DataFinal.HasValue)
                    query = query.Where(x => x.DataConsulta <= filter.DataFinal.Value);

                var data = query
                    .OrderBy(x => x.DataConsulta)
                    .Select(x => new WeatherVO
                    {
                        Cidade = x.Cidade,
                        Temperatura = x.Temperatura,
                        SensacaoTermica = x.SensacaoTermica,
                        Umidade = x.Umidade,
                        Descricao = x.Descricao,
                        DataConsulta = x.DataConsulta
                    })
                    .ToList();

                return new ResultadoVO<List<WeatherVO>>
                {
                    Sucesso = true,
                    Mensagem = "Histórico carregado",
                    Dados = data
                };
            }
            catch (Exception ex)
            {
                return new ResultadoVO<List<WeatherVO>>
                {
                    Sucesso = false,
                    Mensagem = ex.Message
                };
            }
        }

        public ResultadoVO<DashboardVO> GetDashboard(string city)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(city))
                {
                    return new ResultadoVO<DashboardVO>
                    {
                        Sucesso = false,
                        Mensagem = "Informe a cidade"
                    };
                }

                var hoje = DateTime.Now.Date;
                var cidade = city.Trim();

                var dadosHoje = _context.WeatherHistories
                    .Where(x => x.Cidade == cidade && x.DataConsulta.Date == hoje)
                    .ToList();

                if (!dadosHoje.Any())
                {
                    return new ResultadoVO<DashboardVO>
                    {
                        Sucesso = true,
                        Mensagem = "Sem dados hoje",
                        Dados = new DashboardVO()
                    };
                }

                var dashboard = new DashboardVO
                {
                    TemperaturaMedia = dadosHoje.Average(x => x.Temperatura),
                    TemperaturaMaxima = dadosHoje.Max(x => x.Temperatura),
                    TemperaturaMinima = dadosHoje.Min(x => x.Temperatura),
                    UmidadeMedia = (decimal)dadosHoje.Average(x => x.Umidade),
                    UltimasLeituras = dadosHoje
                        .OrderByDescending(x => x.DataConsulta)
                        .Take(5)
                        .Select(x => new WeatherVO
                        {
                            Cidade = x.Cidade,
                            Temperatura = x.Temperatura,
                            SensacaoTermica = x.SensacaoTermica,
                            Umidade = x.Umidade,
                            Descricao = x.Descricao,
                            DataConsulta = x.DataConsulta
                        })
                        .ToList()
                };

                return new ResultadoVO<DashboardVO>
                {
                    Sucesso = true,
                    Mensagem = "Dashboard carregado",
                    Dados = dashboard
                };
            }
            catch (Exception ex)
            {
                return new ResultadoVO<DashboardVO>
                {
                    Sucesso = false,
                    Mensagem = ex.Message
                };
            }
        }
    }
}
