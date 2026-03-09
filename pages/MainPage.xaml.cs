using PracticaRA4.model;
namespace PracticaRA4;

public partial class MainPage : ContentPage
{

    public MainPage(SerieViewModel viewModel)
    {
        InitializeComponent();


        BindingContext = viewModel;
    }
    private void OnThemeChanged(object sender, ToggledEventArgs e)
    {
        // Cambia el tema 
        Application.Current.UserAppTheme = e.Value ? AppTheme.Dark : AppTheme.Light;
    }
}