using Weather.Api.Dtos;

namespace Weather.Api.Interfaces
{
    public interface IWeatherService
    {
        Task<WeatherResponseDto> GetCurrentWeatherByCityAsync(string city);
        Task<WeatherResponseDto> GetCurrentWeatherByCoordsAsync(double lat, double lon);
    }
}
