using conv.Models;
using conv.ViewModels;
using Xunit;

namespace conv.Tests;

public class UnitTest1
{
    private readonly MainViewModel _vm;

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
        _vm = new MainViewModel();

        _vm.FirstCurrency = _rub;
        _vm.SecondCurrency = _usd;
    }

    [Fact]
    public void convert_currency()
    {
        var result = _vm.ConvertCurrency(1000, _rub, _usd);

        Assert.Equal((decimal)10, result);
    }

    [Fact]
    public void change_first_amount()
    {
        _vm.FirstAmount = "1000";

        Assert.Equal("10", _vm.SecondAmount);
    }

    [Fact]
    public void change_second_amount()
    {
        _vm.SecondAmount = "20";

        Assert.Equal("2000", _vm.FirstAmount);
    }

    [Fact]
    public void change_currency()
    {
        _vm.FirstAmount = "1000";
        _vm.SecondCurrency = _eur;

        Assert.Equal("8", _vm.SecondAmount);
    }

    [Fact]
    public void clear_amount()
    {
        _vm.FirstAmount = "1000";
        _vm.FirstAmount = "";

        Assert.Equal("", _vm.SecondAmount);
    }
}