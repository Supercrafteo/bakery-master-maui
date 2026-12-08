using Microsoft.Maui.Controls;

namespace PasteleriaMaui.Views
{
	public partial class RegistrarPastelPage : ContentPage
	{
		public RegistrarPastelPage()
		{
			InitializeComponent();
		}

		private async void OnRegresarClicked(object sender, EventArgs e)
		{
			await PasteleriaMaui.Helpers.NavigationHelper.VolverAsync(this);
		}
	}
}
