using Microsoft.OpenApi.Models;
using WeatherApp.Interfaces;
using WeatherApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IWeatherService, WeatherService>();
builder.Services.AddHttpClient<IWeatherService, WeatherService>(opts =>
{
    opts.BaseAddress = new Uri(builder.Configuration["WeatherService:BaseAddress"]!);
});
builder.Services.AddSwaggerGen(opts =>
{
    opts.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Weather Application Okala",
        Version = "v1",
        Description = "Technical examination(Make sure Api key is set with user Secrets (ApiSettings:ApiKey))"
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Weather Application Okala v1");
    });
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();