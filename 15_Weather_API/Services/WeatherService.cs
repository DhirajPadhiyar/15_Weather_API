using _15_Weather_API.Models;
using System.Text.Json;

namespace _15_Weather_API.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient;
        public WeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<WeatherResponse> GetWeather()
        {
            string url = "https://api.weatherapi.com/v1/current.json?key=74414abcfcd941b0b7983833261706&q=Anand";
            
            var response= await _httpClient.GetAsync(url);

            var json = await response.Content.ReadAsStringAsync();

            using JsonDocument document=JsonDocument.Parse(json);

            var city = document.RootElement
                .GetProperty("location")
                .GetProperty("name")
                .GetString();

            var temperature = document.RootElement
                .GetProperty("current")
                .GetProperty("temp_c")
                .GetDouble();

            var humidity = document.RootElement
                .GetProperty("current")
                .GetProperty("humidity")
                .GetInt32();

            var description = document.RootElement
                                      .GetProperty("current")
                                      .GetProperty("condition")
                                      .GetProperty("text")
                                      .GetString();

            return new WeatherResponse
            {
                City = city,
                Temperature = temperature,
                Humidity = humidity,
                Description = description,
                CurrentTime=DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt")
            };
        }
    }
}
