using Microsoft.Maui.Controls;
using PasteleriaMaui.ViewModels;

namespace PasteleriaMaui.Views;

public partial class CatalogosPage : ContentPage
{
	public CatalogosPage()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
	}

	private async void OnRegresarClicked(object sender, EventArgs e)
	{
		await PasteleriaMaui.Helpers.NavigationHelper.VolverAsync(this);
	}
}