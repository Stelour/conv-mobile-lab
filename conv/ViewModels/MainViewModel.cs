
using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using conv.Models;
using conv.Services;
using System.Globalization;

namespace conv.ViewModels;

using System.Text.Json;
using Microsoft.Maui.Storage;

public class MainViewModel : BindableObject
{
    private readonly ICurrencyService _currencyService;

    public MainViewModel(ICurrencyService currencyService)
    {
        _currencyService = currencyService;
    }

    public ObservableCollection<Currency> Currencies { get; } = new();

    private Currency? _firstCurrency;
    private Currency? _secondCurrency;

    private string _firstAmount = "1";
    private string _secondAmount = "";

    private DateTime _selectedDate = DateTime.Today;

    private string _rateText = "Загрузка курсов...";
    
    
    public DateTime Today { get; } = DateTime.Today;

    private bool _canSelectDate = true;
    
    
    private bool _isCalculating = false;
    private bool _fromFirst = true;
    
    
    private ExchangeRates? _loadedRates;
    
    
    public decimal ConvertCurrency(decimal amount, Currency from, Currency to)
    {
        return amount * (from.Value / from.Nominal) / (to.Value / to.Nominal);
    }
    

    public bool CanSelectDate
    {
        get { return _canSelectDate; }
        set
        {
            _canSelectDate = value;
            OnPropertyChanged();
        }
    }
    

    public Currency? FirstCurrency
    {
        get { return _firstCurrency; }
        set
        {
            _firstCurrency = value;
            OnPropertyChanged();
            Recalculate();
        }
    }

    public Currency? SecondCurrency
    {
        get { return _secondCurrency; }
        set
        {
            _secondCurrency = value;
            OnPropertyChanged();
            Recalculate();
        }
    }

    public string FirstAmount
    {
        get { return _firstAmount; }
        set
        {
            if (_firstAmount == value)
                return;

            _firstAmount = value ?? "";
            OnPropertyChanged();

            if (!_isCalculating)
            {
                _fromFirst = true;
                Recalculate();
            }
        }
    }

    public string SecondAmount
    {
        get { return _secondAmount; }
        set
        {
            if (_secondAmount == value)
                return;

            _secondAmount = value ?? "";
            OnPropertyChanged();

            if (!_isCalculating)
            {
                _fromFirst = false;
                Recalculate();
            }
        }
    }

    public DateTime SelectedDate
    {
        get { return _selectedDate; }
        set
        {
            if (_selectedDate == value)
                return;

            _selectedDate = value;
            OnPropertyChanged();

            _ = LoadRatesAsync();
        }
    }

    public string RateText
    {
        get { return _rateText; }
        set
        {
            _rateText = value;
            OnPropertyChanged();
        }
    }

    public async Task LoadRatesAsync()
    {
        CanSelectDate = false;

        try
        {
            RateText = "Загрузка курсов...";

            ExchangeRates rates =
                await _currencyService.GetRatesAsync(SelectedDate);

            string firstCode = FirstCurrency?.CharCode ?? "RUB";
            string secondCode = SecondCurrency?.CharCode ?? "USD";

            FillCurrencies(rates, firstCode, secondCode);

            _loadedRates = rates;
        }
        catch (Exception ex)
        {
            FirstCurrency = null;
            SecondCurrency = null;
            Currencies.Clear();

            RateText = $"Ошибка: {ex.Message}";
        }
        finally
        {
            CanSelectDate = true;
            Recalculate();
        }
    }
    
    
    private void FillCurrencies(ExchangeRates rates, string firstCode, string secondCode)
    {
        Currencies.Clear();

        Currencies.Add(new Currency
        {
            CharCode = "RUB",
            Name = "Российский рубль",
            Nominal = 1,
            Value = 1
        });

        foreach (Currency currency in rates.Valute.Values)
        {
            Currencies.Add(currency);
        }

        FirstCurrency = Currencies.FirstOrDefault(c => c.CharCode == firstCode) ?? Currencies[0];

        SecondCurrency = Currencies.FirstOrDefault(c => c.CharCode == secondCode) ?? Currencies[0];

        RateText = $"Курс на {rates.Date:dd.MM.yyyy}";
    }
    
    
    private void Recalculate()
    {
        if (_isCalculating || !CanSelectDate)
            return;

        if (FirstCurrency == null || SecondCurrency == null)
            return;

        _isCalculating = true;

        try
        {
            if (_fromFirst)
            {
                if (decimal.TryParse( FirstAmount.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount))
                {
                    decimal result = ConvertCurrency(amount, FirstCurrency, SecondCurrency);

                    SecondAmount = result.ToString("0.######");
                }
                else { SecondAmount = ""; }
            }
            else
            {
                if (decimal.TryParse( SecondAmount.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount))
                {
                    decimal result = ConvertCurrency(amount, SecondCurrency, FirstCurrency);
                    FirstAmount = result.ToString("0.######");
                }
                else { FirstAmount = ""; }
            }
        }
        finally
        {
            _isCalculating = false;
        }
        SaveState();
    }
    
    
    private void SaveState()
    {
        if (_loadedRates == null || FirstCurrency == null || SecondCurrency == null)
            return;

        ConverterState state = new ConverterState
        {
            SelectedDate = SelectedDate,
            Rates = _loadedRates,

            FirstCurrencyCode = FirstCurrency.CharCode,
            SecondCurrencyCode = SecondCurrency.CharCode,

            FirstAmount = FirstAmount,
            SecondAmount = SecondAmount,

            FromFirst = _fromFirst
        };

        string json = JsonSerializer.Serialize(state);

        Preferences.Default.Set("converter_state", json);
    }
    
    public bool RestoreState()
    {
        string json = Preferences.Default.Get("converter_state", "");

        if (json == "")
        {
            return false;
        }

        CanSelectDate = false;

        try
        {
            ConverterState? state = JsonSerializer.Deserialize<ConverterState>(json);

            if (state == null)
            {
                return false;
            }

            _loadedRates = state.Rates;

            _selectedDate = state.SelectedDate;
            OnPropertyChanged(nameof(SelectedDate));

            FillCurrencies(state.Rates, state.FirstCurrencyCode, state.SecondCurrencyCode);

            FirstAmount = state.FirstAmount;
            SecondAmount = state.SecondAmount;

            _fromFirst = state.FromFirst;

            return true;
        }
        catch (Exception)
        {
            return false;
        }
        finally
        {
            CanSelectDate = true;
        }
    }
}
