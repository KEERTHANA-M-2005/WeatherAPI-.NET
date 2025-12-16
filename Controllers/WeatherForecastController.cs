using Microsoft.AspNetCore.Mvc;
using WeatherApi.Models;

namespace WeatherApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries =
        {
            "Freezing", "Bracing", "Chilly", "Cool",
            "Mild", "Warm", "Hot", "Scorching"
        };

        /// <summary>
        /// Returns 5 days weather forecast
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<WeatherForecast>> Get()
        {
            var data = Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast
                {
                    Date = DateTime.Now.AddDays(index),
                    TemperatureC = Random.Shared.Next(-10, 40),
                    Summary = Summaries[Random.Shared.Next(Summaries.Length)]
                });

            return Ok(data);
        }
    }
}
