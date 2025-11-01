using WeatherApp.Dto;
using WeatherApp.Services;

namespace TestProject;
using Moq;
using Moq.Protected;
using NUnit.Framework;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

[TestFixture]
public class WeatherServiceTests
{
    private WeatherService _service;
    private Mock<HttpMessageHandler> _httpHandlerMock;
    private HttpClient _httpClient;
    private Mock<IConfiguration> _configMock;

    [SetUp]
    public void Setup()
    {
        _configMock = new Mock<IConfiguration>();
        _configMock.Setup(c => c["ApiSettings:ApiKey"]).Returns("fake-key");

        _httpHandlerMock = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_httpHandlerMock.Object)
        {
            BaseAddress = new System.Uri("https://api.openweathermap.org/")
        };

        _service = new WeatherService(_httpClient, _configMock.Object);
    }

    [TearDown]
    public void TearDown()
    {
        _httpClient.Dispose();
    }

    [Test]
    public async Task GetWeatherByCity_ShouldReturnExpectedResult()
    {
        var geo = new List<WeatherApp.Dto.GeoLocationDto> 
        { 
            new WeatherApp.Dto.GeoLocationDto(
                Name: "Tehran",
                LocalNames: new Dictionary<string,string> { { "en", "Tehran" } },
                Lat: 12.34,
                Lon: 56.78,
                Country: "IR"
            ) 
        };

        _httpHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.Is<HttpRequestMessage>(r => r.RequestUri!.AbsolutePath.Contains("geo/1.0/direct")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = JsonContent.Create(geo)
            });

        var air = new WeatherApp.Dto.AirQualityResponseDto
        {
            List = new List<WeatherApp.Dto.AirQualityData>
            {
                new WeatherApp.Dto.AirQualityData
                {
                    Main = new WeatherApp.Dto.AirQualityIndex { Aqi = 1 },
                    Components = new WeatherApp.Dto.AirComponents { Co = 1, No2 = 2, O3 = 3 }
                }
            }
        };

        _httpHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.Is<HttpRequestMessage>(r => r.RequestUri!.AbsolutePath.Contains("air_pollution")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = JsonContent.Create(air)
            });

        var weather = new WeatherApp.Dto.CurrentWeatherResponseDto
        {
            Main = new WeatherApp.Dto.MainWeather { Temp = 25, Humidity = 60 },
            Wind = new WeatherApp.Dto.Wind { Speed = 5 }
        };

        _httpHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.Is<HttpRequestMessage>(r => r.RequestUri!.AbsolutePath.Contains("weather")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = JsonContent.Create(weather)
            });

        var result = await _service.GetWeatherByCity("Tehran");

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Temprature, Is.EqualTo(25));
        Assert.That(result.Humidity, Is.EqualTo(60));
        Assert.That(result.WindSpeed, Is.EqualTo(5));
        Assert.That(result.Aqi, Is.EqualTo(1));
        Assert.That(result.Lat, Is.EqualTo(12.34));
        Assert.That(result.Lon, Is.EqualTo(56.78));
    }
}