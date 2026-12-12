using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMemoryCache();

var app = builder.Build();

var cache = app.Services.GetRequiredService<IMemoryCache>();
var client = new HttpClient();

app.MapGet("/daily_json.js", () =>
{
    return GetRatesAsync("daily_json.js");
});

app.MapGet("/archive/{year:int}/{month:int}/{day:int}/daily_json.js",
    (int year, int month, int day, [FromServices]IMemoryCache cache2) =>
    {
        string path = $"archive/{year:D4}/{month:D2}/{day:D2}/daily_json.js";

        return GetRatesAsync(path);
    });

async Task<IResult> GetRatesAsync(string path)
{
    if (cache.TryGetValue(path, out string? json))
    {
        Console.WriteLine($"CACHE: {path}");

        if (json == null)
            return Results.NotFound();

        return Results.Content(json, "application/json");
    }

    Console.WriteLine($"CBR: {path}");

    string url = $"https://www.cbr-xml-daily.ru/{path}";

    using var response = await client.GetAsync(url);

    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
    {
        cache.Set<string?>(path, null, TimeSpan.FromMinutes(5));

        return Results.NotFound();
    }

    if (!response.IsSuccessStatusCode)
    {
        return Results.StatusCode((int)response.StatusCode);
    }

    json = await response.Content.ReadAsStringAsync();

    cache.Set(path, json, TimeSpan.FromMinutes(10));

    return Results.Content(json, "application/json");
}

app.Run();