using Microsoft.AspNetCore.Mvc;
using WeatherApp.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly IWeatherService _weatherService;

    public WeatherController(IWeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    [HttpGet("GetWeatherByCityName")]
    public async Task<IActionResult> GetWeatherByName([FromQuery] string cityName)
    {
        if (string.IsNullOrWhiteSpace(cityName))
            return BadRequest("City name cannot be empty.");

        try
        {
            var response = await _weatherService.GetWeatherByCity(cityName);

            if (response is null)
                return NotFound($"No weather data found for city '{cityName}'.");

            return Ok(response);
        }
        catch (HttpRequestException ex)
        {
            // Handles network or API-level errors
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { message = "Weather service is currently unavailable.", detail = ex.Message });
        }
        catch (Exception ex)
        {
            // Handles unexpected exceptions
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "An unexpected error occurred.", detail = ex.Message });
        }
    }

}