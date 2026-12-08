namespace PasteleriaMaui.Views;

public partial class EditarPastelPage : ContentPage
{
	public EditarPastelPage()
	{
		InitializeComponent();
	}

	private async void OnRegresarClicked(object sender, EventArgs e)
	{
		await PasteleriaMaui.Helpers.NavigationHelper.VolverAsync(this);
	}
}
