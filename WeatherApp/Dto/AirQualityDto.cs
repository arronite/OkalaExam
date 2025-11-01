
namespace WeatherApp.Dto;

using System.Collections.Generic;
using System.Text.Json.Serialization;

public class AirQualityResponseDto
{
    [JsonPropertyName("coord")]
    public Coord Coord { get; set; } = new(); // [lon, lat]

    [JsonPropertyName("list")]
    public List<AirQualityData> List { get; set; } = new();
}

public class AirQualityData
{
    [JsonPropertyName("dt")]
    public long DateTimeUnix { get; set; }

    [JsonPropertyName("main")]
    public AirQualityIndex Main { get; set; } = new();

    [JsonPropertyName("components")]
    public AirComponents Components { get; set; } = new();
}

public class AirQualityIndex
{
    // Use nullable double in case the API sometimes returns null
    [JsonPropertyName("aqi")]
    public double Aqi { get; set; }
}

public class AirComponents
{
    [JsonPropertyName("co")]
    public double Co { get; set; }

    [JsonPropertyName("no")]
    public double No { get; set; }

    [JsonPropertyName("no2")]
    public double No2 { get; set; }

    [JsonPropertyName("o3")]
    public double O3 { get; set; }

    [JsonPropertyName("so2")]
    public double So2 { get; set; }

    [JsonPropertyName("pm2_5")]
    public double Pm2_5 { get; set; }

    [JsonPropertyName("pm10")]
    public double Pm10 { get; set; }

    [JsonPropertyName("nh3")]
    public double Nh3 { get; set; }
}
