namespace PasteleriaMaui.Views;

public partial class PastelesReclamosPage : ContentPage
{
	public PastelesReclamosPage()
	{
		InitializeComponent();
	}

	private async void OnRegresarClicked(object sender, EventArgs e)
	{
		await PasteleriaMaui.Helpers.NavigationHelper.VolverAsync(this);
	}
}