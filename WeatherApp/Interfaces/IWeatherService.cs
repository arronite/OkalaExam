using WeatherApp.Dto;

namespace WeatherApp.Interfaces;

public interface IWeatherService
{
    public Task<GetWeatherByCityResponseDto> GetWeatherByCity(string cityName);
}