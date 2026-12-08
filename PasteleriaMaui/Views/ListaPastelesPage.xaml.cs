using PasteleriaMaui.ViewModels;

namespace PasteleriaMaui.Views;

public partial class ListaPastelesPage : ContentPage
{
	private ListaPastelesViewModel _viewModel;

	public ListaPastelesPage()
	{
		InitializeComponent();
		_viewModel = new ListaPastelesViewModel();
		BindingContext = _viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		
        if (AppSession.CurrentUser?.Rol == "Cliente")
        {
            this.Title = "Menú";
            BtnRegistrarPastel.IsVisible = false;
        }
        else 
        {
            this.Title = "Lista de Pasteles";
            BtnRegistrarPastel.IsVisible = true;
        }

        await _viewModel.CargarPasteles();
	}

    private async void OnCrearPersonalizadoClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(PedidoPersonalizadoPage));
    }

    private async void OnExpandImageTapped(object sender, TappedEventArgs e)
    {
        var url = e.Parameter as string;
        if (!string.IsNullOrWhiteSpace(url))
        {
            await Navigation.PushModalAsync(new ImagenLightboxPage(url), true);
        }
    }

    private async void OnRegresarClicked(object sender, EventArgs e)
    {
        await PasteleriaMaui.Helpers.NavigationHelper.VolverAsync(this);
    }
}