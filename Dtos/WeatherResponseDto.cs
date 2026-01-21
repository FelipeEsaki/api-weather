namespace Weather.Api.Dtos
{
    public class WeatherResponseDto
    {
        public required CurrentWeatherDto Current { get; set; }
        public List<FiveDaysForecastDto> Forecast { get; set; } = new();
    }

    // CURRENT
    public class CurrentWeatherDto
    {
        public required CoordinatesDto Coords { get; set; }
        public required WeatherInfosDto Weather { get; set; }
        public required MainDto Main { get; set; }
        public required string Name { get; set; }
        public required long Dt { get; set; }
    }

    public class CoordinatesDto
    {
        public double Lat { get; set; }
        public double Lon { get; set; }
    }

    public class WeatherInfosDto
    {
        public required string Main { get; set; }
        public required string Description { get; set; }
        public required string Icon { get; set; }
    }

    public class MainDto
    {
        public double Temp { get; set; }
        public double Temp_min { get; set; }
        public double Temp_max { get; set; }
        public int Humidity { get; set; }
    }

    // FORECAST ITEM
    public class FiveDaysForecastDto
    {
        public long Dt { get; set; }
        public double Temp { get; set; }
        public double TempMin { get; set; }
        public double TempMax { get; set; }
        public int Humidity { get; set; }
        public int Clouds { get; set; }
        public required string WeatherMain { get; set; }
        public required string WeatherDescription { get; set; }
        public required string Icon { get; set; }
    }
}
