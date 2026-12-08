using System.Text.RegularExpressions;
using PasteleriaMaui.Models;
using PasteleriaMaui.Services;

namespace PasteleriaMaui.Views
{
    public partial class RegisterPage : ContentPage
    {
        private readonly AuthService _authService;

        public RegisterPage()
        {
            InitializeComponent();
            _authService = new AuthService();
        }

        private static List<string> ObtenerRequisitosFaltantes(string? password)
        {
            var faltantes = new List<string>();
            var valor = password ?? string.Empty;

            if (valor.Length < 8)
                faltantes.Add("mínimo 8 caracteres");
            if (!valor.Any(char.IsUpper))
                faltantes.Add("al menos una letra mayúscula (A-Z)");
            if (!valor.Any(char.IsLower))
                faltantes.Add("al menos una letra minúscula (a-z)");
            if (!valor.Any(char.IsDigit))
                faltantes.Add("al menos un número (0-9)");
            if (!valor.Any(c => !char.IsLetterOrDigit(c)))
                faltantes.Add("al menos un carácter especial (ej. @, $, !, %, *, ?, #, .)");

            return faltantes;
        }

        private void OnPasswordTextChanged(object sender, TextChangedEventArgs e)
        {
            var password = e.NewTextValue ?? string.Empty;
            bool tieneTexto = password.Length > 0;

            bool okLongitud = password.Length >= 8;
            bool okMayuscula = password.Any(char.IsUpper);
            bool okMinuscula = password.Any(char.IsLower);
            bool okNumero = password.Any(char.IsDigit);
            bool okEspecial = password.Any(c => !char.IsLetterOrDigit(c));

            ActualizarEstadoRequisito(LblReqLongitud, okLongitud, tieneTexto, "Mínimo 8 caracteres");
            ActualizarEstadoRequisito(LblReqMayuscula, okMayuscula, tieneTexto, "Al menos una letra mayúscula (A-Z)");
            ActualizarEstadoRequisito(LblReqMinuscula, okMinuscula, tieneTexto, "Al menos una letra minúscula (a-z)");
            ActualizarEstadoRequisito(LblReqNumero, okNumero, tieneTexto, "Al menos un número (0-9)");
            ActualizarEstadoRequisito(LblReqEspecial, okEspecial, tieneTexto, "Al menos un carácter especial (@, $, !, %, *, ?, #, .)");

            var faltantesResumen = new List<string>();
            if (!okLongitud) faltantesResumen.Add("mínimo 8 caracteres");
            if (!okMayuscula || !okMinuscula) faltantesResumen.Add("letras (mayúsculas y minúsculas)");
            if (!okNumero) faltantesResumen.Add("números");
            if (!okEspecial) faltantesResumen.Add("caracteres especiales");

            if (!tieneTexto)
            {
                LblResumenPassword.Text = "Requisitos de seguridad de tu contraseña:";
                LblResumenPassword.TextColor = Color.FromArgb("#5D4037");
                PasswordChecklistBorder.Stroke = Color.FromArgb("#EAE4DB");
                PasswordChecklistBorder.BackgroundColor = Color.FromArgb("#FAF8F5");
            }
            else if (faltantesResumen.Count == 0)
            {
                LblResumenPassword.Text = "✓ Contraseña válida y segura";
                LblResumenPassword.TextColor = Color.FromArgb("#2E7D32");
                PasswordChecklistBorder.Stroke = Color.FromArgb("#A5D6A7");
                PasswordChecklistBorder.BackgroundColor = Color.FromArgb("#F1F8E9");
            }
            else
            {
                LblResumenPassword.Text = "Falta: " + string.Join(", ", faltantesResumen);
                LblResumenPassword.TextColor = Color.FromArgb("#C62828");
                PasswordChecklistBorder.Stroke = Color.FromArgb("#FFCDD2");
                PasswordChecklistBorder.BackgroundColor = Color.FromArgb("#FFF5F5");
            }
        }

        private static void ActualizarEstadoRequisito(Label label, bool cumplido, bool tieneTexto, string descripcion)
        {
            if (cumplido)
            {
                label.Text = $"✓ {descripcion}";
                label.TextColor = Color.FromArgb("#2E7D32");
            }
            else if (tieneTexto)
            {
                label.Text = $"✗ Falta: {descripcion}";
                label.TextColor = Color.FromArgb("#C62828");
            }
            else
            {
                label.Text = $"○ {descripcion}";
                label.TextColor = Color.FromArgb("#8D6E63");
            }
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            var nombre = NombreEntry.Text;
            var email = EmailEntry.Text;
            var telefono = TelefonoEntry.Text;
            var password = PasswordEntry.Text;

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(telefono) || string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Error", "Llena todos los campos", "OK");
                return;
            }

            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!emailRegex.IsMatch(email))
            {
                await DisplayAlert("Error", "Formato de correo inválido", "OK");
                return;
            }

            var faltantes = ObtenerRequisitosFaltantes(password);
            if (faltantes.Count > 0)
            {
                await DisplayAlert(
                    "Contraseña incompleta",
                    "A tu contraseña le falta:\n• " + string.Join("\n• ", faltantes),
                    "OK");
                return;
            }

            var user = await _authService.RegisterAsync(nombre, email, telefono, password);
            if (user != null)
            {
                AppSession.CurrentUser = user;
                Application.Current.MainPage = new AppShell();
            }
            else
            {
                var detalle = !string.IsNullOrWhiteSpace(_authService.LastErrorMessage)
                    ? _authService.LastErrorMessage
                    : "No se pudo registrar (quizás el correo ya existe)";
                await DisplayAlert("Error", detalle, "OK");
            }
        }

        private void OnBackClicked(object sender, EventArgs e)
        {
            Application.Current.MainPage = new LoginPage();
        }

        private void OnTogglePasswordVisibilityClicked(object sender, EventArgs e)
        {
            PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
            if (sender is Button button)
            {
                button.Text = PasswordEntry.IsPassword ? "◉" : "◠";
            }
        }
    }
}
