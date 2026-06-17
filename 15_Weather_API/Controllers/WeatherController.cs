using Microsoft.AspNetCore.Mvc;
using _15_Weather_API.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace _15_Weather_API.Controllers
{
    public class WeatherController : Controller
    {
        private readonly WeatherService _weatherService;
        public WeatherController(WeatherService weatherService)
        {
            _weatherService = weatherService;
        }
        public async Task<IActionResult> Index()
        {
            var weather = await _weatherService.GetWeather();
            return View(weather);
        }
    }
}
