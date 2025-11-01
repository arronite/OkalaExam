using WeatherApp.Dto;
using WeatherApp.Interfaces;

namespace WeatherApp.Services;

public class WeatherService : IWeatherService
{
    private readonly string _apiKey;
    private readonly HttpClient _client;
    private readonly IConfiguration _configuration;

    public WeatherService(HttpClient client, IConfiguration configuration)
    {
        _client = client;
        _configuration = configuration;
        _apiKey = _configuration["ApiSettings:ApiKey"];
    }

    public async Task<GetWeatherByCityResponseDto> GetWeatherByCity(string cityName)
    {
        var LocationInfo = await GetGeoLocationByCityName(cityName);

        var PolutionData = await GetPolutionByCoords(LocationInfo.Lat, LocationInfo.Lon);

        var response =
            await _client.GetAsync(
                $"data/2.5/weather?lat={LocationInfo.Lat}&lon={LocationInfo.Lon}&exclude=minutely,hourly,daily,alerts&units=metric&appid={_apiKey}");
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadFromJsonAsync<CurrentWeatherResponseDto>();


        return new GetWeatherByCityResponseDto(content.Main.Temp, content.Main.Humidity, content.Wind.Speed,
            PolutionData.List[0].Main.Aqi, PolutionData.List[0].Components, LocationInfo.Lat, LocationInfo.Lon);
    }

    private async Task<GeoLocationDto> GetGeoLocationByCityName(string cityName)
    {
        var response =
            await _client.GetAsync($"geo/1.0/direct?q={cityName}&appid={_apiKey}");
        response.EnsureSuccessStatusCode();
        var location = await response.Content.ReadFromJsonAsync<List<GeoLocationDto>>();
        return location.FirstOrDefault();
    }

    private async Task<AirQualityResponseDto> GetPolutionByCoords(double Lat, double Lon)
    {
        var response =
            await _client.GetAsync($"data/2.5/air_pollution?lat={Lat}&lon={Lon}&appid={_apiKey}");
        response.EnsureSuccessStatusCode();
        var polutionData = await response.Content.ReadFromJsonAsync<AirQualityResponseDto>();

        return polutionData;
    }
}