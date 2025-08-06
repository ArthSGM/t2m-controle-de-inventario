using Microsoft.AspNetCore.Mvc;

namespace t2mbackend.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    private readonly ILogger<WeatherForecastController> _logger;

    private string Nome { get; set;}

    public WeatherForecastController(ILogger<WeatherForecastController> logger, string nome)
    {
        Nome = nome;
        _logger = logger;
    }

    [HttpPost(Name = "PostWeatherForecast")]
    public IEnumerable<WeatherForecast> Post()
    {
        Console.WriteLine(Nome);

        return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        })
        .ToArray();
    }
}
