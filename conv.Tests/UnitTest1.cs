using conv.Models;
using conv.ViewModels;
using Xunit;
using conv.Services;
using Moq;

namespace conv.Tests;

public class UnitTest1
{
    private readonly MainViewModel mvm;
    private readonly Mock<ICurrencyService> moq2;

    private readonly Currency _rub = new Currency
    {
        CharCode = "RUB",
        Nominal = 1,
        Value = 1
    };

    private readonly Currency _usd = new Currency
    {
        CharCode = "USD",
        Nominal = 1,
        Value = 100
    };

    private readonly Currency _eur = new Currency
    {
        CharCode = "EUR",
        Nominal = 1,
        Value = 125
    };

    public UnitTest1()
    {
        moq2 = new Mock<ICurrencyService>();
        mvm = new MainViewModel(moq2.Object);
        
        mvm.FirstCurrency = _rub;
        mvm.SecondCurrency = _usd;
    }

    [Fact]
    public void convert_currency()
    {
        var result = mvm.ConvertCurrency(1000, _rub, _usd);

        Assert.Equal((decimal)10, result);
    }

    [Fact]
    public void change_first_amount()
    {
        mvm.FirstAmount = "1000";

        Assert.Equal("10", mvm.SecondAmount);
    }

    [Fact]
    public void change_second_amount()
    {
        mvm.SecondAmount = "20";

        Assert.Equal("2000", mvm.FirstAmount);
    }

    [Fact]
    public void change_currency()
    {
        mvm.FirstAmount = "1000";
        mvm.SecondCurrency = _eur;

        Assert.Equal("8", mvm.SecondAmount);
    }

    [Fact]
    public void clear_amount()
    {
        mvm.FirstAmount = "1000";
        mvm.FirstAmount = "";

        Assert.Equal("", mvm.SecondAmount);
    }
    
    [Fact]
    public async Task load_rates_error()
    {
        moq2.Setup(s => s.GetRatesAsync(mvm.SelectedDate)).ThrowsAsync(new Exception("err"));

        await mvm.LoadRatesAsync();

        Assert.Equal("Ошибка: err", mvm.RateText);
    }
}