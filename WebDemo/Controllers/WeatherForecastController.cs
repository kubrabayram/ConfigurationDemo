using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace WebDemo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;
        private readonly IOptionsSnapshot<WebDemoConfig> _webDemoConfig;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, IOptionsSnapshot<WebDemoConfig> webDemoConfig)
        {
            _logger = logger;
            _webDemoConfig = webDemoConfig;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
         
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast (
                _webDemoConfig.Value.City,


                DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                Random.Shared.Next(-20, 55),
                Summaries[Random.Shared.Next(Summaries.Length)]
            ))
            .ToArray();
        }
    }
}
