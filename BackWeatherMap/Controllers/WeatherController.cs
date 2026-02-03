using BackWeatherMap.Interface;
using BackWeatherMap.ValueObjects;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace BackWeatherMap.Controllers
{
    [ApiController]
    [Route("api/weather")]
    public class WeatherController : ControllerBase
    {
        private readonly IWeatherBO _weatherBO;

        public WeatherController(IWeatherBO weatherBO)
        {
            _weatherBO = weatherBO;
        }

        [HttpGet("current")]
        public ActionResult<ResultadoVO<WeatherVO>> GetCurrentWeather([FromQuery] string city)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                return BadRequest(new ResultadoVO<WeatherVO>
                {
                    Sucesso = false,
                    Mensagem = "Informe a cidade"
                });
            }

            var result = _weatherBO.GetCurrentWeather(city);
            return Ok(result);
        }

        [HttpPost("history")]
        public ActionResult<ResultadoVO<List<WeatherVO>>> GetHistory([FromBody] WeatherFilterVO filter)
        {
            var result = _weatherBO.GetHistory(filter);
            return Ok(result);
        }

        [HttpGet("dashboard")]
        public ActionResult<ResultadoVO<DashboardVO>> GetDashboard([FromQuery] string city)
        {
            var result = _weatherBO.GetDashboard(city);
            return Ok(result);
        }

        [HttpGet("history-all")]
        public ActionResult<ResultadoVO<List<WeatherVO>>> GetHistoryAll()
        {
            var result = _weatherBO.GetHistory(new WeatherFilterVO());
            return Ok(result);
        }
    }
}
