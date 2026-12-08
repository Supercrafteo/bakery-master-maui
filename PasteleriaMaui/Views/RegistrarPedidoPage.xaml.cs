using Microsoft.Maui.Controls;
using PasteleriaMaui.ViewModels;

namespace PasteleriaMaui.Views
{
    public partial class RegistrarPedidoPage : ContentPage
    {
        public RegistrarPedidoPage(RegistrarPedidoViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        public RegistrarPedidoPage() : this(new RegistrarPedidoViewModel())
        {
        }

        private async void OnRegresarClicked(object sender, EventArgs e)
        {
            await PasteleriaMaui.Helpers.NavigationHelper.VolverAsync(this);
        }
    }
}
