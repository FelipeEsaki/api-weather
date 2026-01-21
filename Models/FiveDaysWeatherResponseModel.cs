using System.Text.Json.Serialization;

namespace Weather.Api.Models
{
    public class FiveDaysWeatherResponse
    {
        [JsonPropertyName("cod")]
        public string Cod { get; set; } = default!;

        [JsonPropertyName("message")]
        public int Message { get; set; }

        [JsonPropertyName("cnt")]
        public int Cnt { get; set; }

        [JsonPropertyName("list")]
        public List<FiveDaysForecastItem> List { get; set; } = new();

        [JsonPropertyName("city")]
        public FiveDaysCityInfo City { get; set; } = default!;
    }

    public class FiveDaysForecastItem
    {
        [JsonPropertyName("dt")]
        public long Dt { get; set; }

        [JsonPropertyName("main")]
        public FiveDaysMainInfo Main { get; set; } = default!;

        [JsonPropertyName("weather")]
        public List<FiveDaysWeatherInfo> Weather { get; set; } = new();

        [JsonPropertyName("clouds")]
        public FiveDaysClouds Clouds { get; set; } = default!;

        [JsonPropertyName("wind")]
        public FiveDaysWind Wind { get; set; } = default!;

        [JsonPropertyName("visibility")]
        public int Visibility { get; set; }

        [JsonPropertyName("pop")]
        public double Pop { get; set; }

        [JsonPropertyName("rain")]
        public FiveDaysRain? Rain { get; set; }

        [JsonPropertyName("snow")]
        public FiveDaysSnow? Snow { get; set; }

        [JsonPropertyName("sys")]
        public FiveDaysSys Sys { get; set; } = default!;

        [JsonPropertyName("dt_txt")]
        public string DtTxt { get; set; } = default!;
    }

    public class FiveDaysMainInfo
    {
        [JsonPropertyName("temp")]
        public double Temp { get; set; }

        [JsonPropertyName("feels_like")]
        public double FeelsLike { get; set; }

        [JsonPropertyName("temp_min")]
        public double TempMin { get; set; }

        [JsonPropertyName("temp_max")]
        public double TempMax { get; set; }

        [JsonPropertyName("pressure")]
        public int Pressure { get; set; }

        [JsonPropertyName("sea_level")]
        public int? SeaLevel { get; set; }

        [JsonPropertyName("grnd_level")]
        public int? GrndLevel { get; set; }

        [JsonPropertyName("humidity")]
        public int Humidity { get; set; }

        [JsonPropertyName("temp_kf")]
        public double TempKf { get; set; }
    }

    public class FiveDaysWeatherInfo
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("main")]
        public string Main { get; set; } = default!;

        [JsonPropertyName("description")]
        public string Description { get; set; } = default!;

        [JsonPropertyName("icon")]
        public string Icon { get; set; } = default!;
    }

    public class FiveDaysClouds
    {
        [JsonPropertyName("all")]
        public int All { get; set; }
    }

    public class FiveDaysWind
    {
        [JsonPropertyName("speed")]
        public double Speed { get; set; }

        [JsonPropertyName("deg")]
        public int Deg { get; set; }

        [JsonPropertyName("gust")]
        public double? Gust { get; set; }
    }

    public class FiveDaysRain
    {
        [JsonPropertyName("3h")]
        public double? ThreeHours { get; set; }
    }

    public class FiveDaysSnow
    {
        [JsonPropertyName("3h")]
        public double? ThreeHours { get; set; }
    }

    public class FiveDaysSys
    {
        [JsonPropertyName("pod")]
        public string Pod { get; set; } = default!;
    }

    public class FiveDaysCityInfo
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = default!;

        [JsonPropertyName("coord")]
        public FiveDaysCoord Coord { get; set; } = default!;

        [JsonPropertyName("country")]
        public string Country { get; set; } = default!;

        [JsonPropertyName("population")]
        public int Population { get; set; }

        [JsonPropertyName("timezone")]
        public int Timezone { get; set; }

        [JsonPropertyName("sunrise")]
        public long Sunrise { get; set; }

        [JsonPropertyName("sunset")]
        public long Sunset { get; set; }
    }

    public class FiveDaysCoord
    {
        [JsonPropertyName("lat")]
        public double Lat { get; set; }

        [JsonPropertyName("lon")]
        public double Lon { get; set; }
    }
}
