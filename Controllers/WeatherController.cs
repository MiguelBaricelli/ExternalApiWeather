using ExternalApiWeather.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Runtime.InteropServices.JavaScript;

namespace ExternalApiWeather.Controllers
{
    public class WeatherController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public WeatherController(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["WeatherApi:ApiKey"];
        }

        public async Task<IActionResult> Index(string city)
        {

            if (string.IsNullOrEmpty(city))
            {
                return View();
            }

            var WeatherData = await GetWeatherData(city);

            if (WeatherData == null)
            {
                ViewBag.ErrorMessagem = "Request error or city not found";
                return View();

            }



            return View(WeatherData);
        }

        private async Task<WeatherData> GetWeatherData(string city)
        {

            try
            {
                var url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={_apiKey}&units=metric&lang=pt_br";

                var response = await _httpClient.GetStringAsync(url);

                if (response.Contains("city not found"))
                {
                    return null;
                }

                var data = JObject.Parse(response);

                var weather = new WeatherData
                {
                    City = data["name"].ToString(),
                    Temperature = data["temp"].ToString(),
                    Condition = data["weather"][0]["description"].ToString(),
                    Humidity = data["main"]["humidity"].ToString(),
                    WindSpeed = data["wind"]["speed"].ToString()
                };

                return weather;
            }
            catch (Exception ex)
            {
                return null;
            }

        }
    }
}

