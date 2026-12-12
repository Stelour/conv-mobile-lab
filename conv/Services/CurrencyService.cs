using System.Net;
using System.Net.Http;
using System.Text.Json;
using conv.Models;

namespace conv.Services;

public interface ICurrencyService
{
    Task<ExchangeRates> GetRatesAsync(DateTime date);
}

public class CurrencyService : ICurrencyService
{
    private static readonly HttpClient _client = new();

    private const string BaseUrl = "http://127.0.0.1:5050";

    public async Task<ExchangeRates> GetRatesAsync(DateTime date)
    {
        if (date.Date == DateTime.Today)
        {
            ExchangeRates? latest = await DownloadAsync(
                $"{BaseUrl}/daily_json.js");

            if (latest != null && latest.Date.Date <= date.Date)
            {
                return latest;
            }

            await Task.Delay(2100);
        }

        for (int i = 0; i < 30; i++)
        {
            string url = $"{BaseUrl}/archive/{date:yyyy'/'MM'/'dd}/daily_json.js";

            ExchangeRates? rates = await DownloadAsync(url);

            if (rates != null && rates.Date.Date <= date.Date)
            {
                return rates;
            }

            date = date.AddDays(-1);

            await Task.Delay(2100);
        }

        throw new Exception("Курсы валют не найдены");
    }

    private async Task<ExchangeRates?> DownloadAsync(string url)
    {
        using HttpResponseMessage response = await _client.GetAsync(url);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<ExchangeRates>(json);
    }
}