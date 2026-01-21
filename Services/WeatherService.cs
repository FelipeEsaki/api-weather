using Weather.Api.Dtos;
using Weather.Api.Interfaces;
using Weather.Api.Models;
using System.Net;
using Weather.Api.Exceptions;

namespace Weather.Api.Services
{
    public class WeatherService: IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public WeatherService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        private async Task<WeatherResponseDto> GetWeatherAsync(string query)
        {
            try
            {
                var apiKey = _configuration["openWeather:ApiKey"];
                var baseUrl = _configuration["openWeather:BaseUrl"];

                var urlCurrent = $"{baseUrl}/weather?" + $"{query}&appid={apiKey}&units=metric&lang=pt_br";
                var urlForecast = $"{baseUrl}/forecast?" + $"{query}&appid={apiKey}&units=metric&lang=pt_br";

                var currentResponse = await _httpClient.GetAsync(urlCurrent);
                var forescastResponse = await _httpClient.GetAsync(urlForecast);

                if (currentResponse.StatusCode == HttpStatusCode.NotFound || forescastResponse.StatusCode == HttpStatusCode.NotFound)
                {
                    throw new WeatherNotFoundException("Cidade não encontrada!");
                }

                if (!currentResponse.IsSuccessStatusCode || !forescastResponse.IsSuccessStatusCode)
                {
                    throw new ExternalWeatherServiceException("Erro ao consultar o serviço");
                }

                var currentContent = await currentResponse.Content.ReadFromJsonAsync<OpenWeatherResponse>() ?? throw new ExternalWeatherServiceException("Resposta inválida do serviço");
                var forecastContent = await forescastResponse.Content.ReadFromJsonAsync<FiveDaysWeatherResponse>() ?? throw new ExternalWeatherServiceException("Resposta inválida do serviço");
                
                return new WeatherResponseDto
                {
                    Current = new CurrentWeatherDto
                    {
                        Name = currentContent.Name,
                        Coords = new CoordinatesDto
                        {
                            Lat = currentContent.Coord.Lat,
                            Lon = currentContent.Coord.Lon
                        },
                        Weather = new WeatherInfosDto
                        {
                            Main = currentContent.Weather.First().Main,
                            Description = currentContent.Weather.First().Description,
                            Icon = currentContent.Weather.First().Icon
                        },
                        Main = new MainDto
                        {
                            Temp = currentContent.Main.Temp,
                            Temp_max = currentContent.Main.TempMax,
                            Temp_min = currentContent.Main.TempMin,
                            Humidity = currentContent.Main.Humidity
                        },
                        Dt = currentContent.Dt
                    },

                    Forecast = forecastContent.List
                    .GroupBy(x => DateTimeOffset.FromUnixTimeSeconds(x.Dt).Date)
                    .Take(5)
                    .Select(dayGroup =>
                    {
                        // Pega o horário mais próximo do meio dia para representar
                        var representative = dayGroup
                            .OrderBy(x => Math.Abs(
                                DateTimeOffset.FromUnixTimeSeconds(x.Dt).Hour - 12
                            ))
                            .First();

                        return new FiveDaysForecastDto
                        {
                            Dt = representative.Dt,

                            Temp = representative.Main.Temp,
                            TempMin = dayGroup.Min(x => x.Main.TempMin),
                            TempMax = dayGroup.Max(x => x.Main.TempMax),

                            Humidity = representative.Main.Humidity,
                            Clouds = representative.Clouds.All,

                            WeatherMain = representative.Weather.First().Main,
                            WeatherDescription = representative.Weather.First().Description,
                            Icon = representative.Weather.First().Icon
                        };
                    })
                        .ToList()
                };

            } 
            catch (HttpRequestException)
            {
                throw new ExternalWeatherServiceException(
                    "Não foi possível se comunicar com o serviço de clima."
                );
            }
        }

        public async Task<WeatherResponseDto> GetCurrentWeatherByCityAsync(string city)
        {
            var query = $"q={city}";
            return await GetWeatherAsync(query);
        }

        public async Task<WeatherResponseDto> GetCurrentWeatherByCoordsAsync(double lat, double lon)
        {
            var query = $"lat={lat}&lon={lon}";
            return await GetWeatherAsync(query);
        }
    }
}
