using FastEndpoints;
using FastendPointApp.Repositories;
using FastendPointApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Register FastEndpoints
builder.Services.AddFastEndpoints();

// Register repository
builder.Services.AddSingleton<IVideoGameRepository, VideoGameRepository>();

// Register service
builder.Services.AddScoped<IVideoGameService, VideoGameService>();

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Use FastEndpoints
app.UseFastEndpoints();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
