using conv.ViewModels;

namespace conv;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_viewModel.Currencies.Count == 0)
        {
            if (!_viewModel.RestoreState())
            {
                await _viewModel.LoadRatesAsync();
            }
        }
    }
}