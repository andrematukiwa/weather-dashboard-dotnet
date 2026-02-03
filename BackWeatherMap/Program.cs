using BackWeatherMap.Business;
using BackWeatherMap.Infraestrutura;
using BackWeatherMap.Interface;
using BackWeatherMap.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IWeatherBO, WeatherBO>();
builder.Services.AddHttpClient<IOpenWeatherService, OpenWeatherService>();

builder.Services.AddDbContext<WeatherDbContext>(options =>
    options.UseInMemoryDatabase("WeatherDb"));

builder.Services.Configure<WeatherSettings>(builder.Configuration.GetSection("WeatherSettings"));

builder.Services.AddHostedService<WeatherBackgroundService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
