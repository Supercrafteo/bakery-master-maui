namespace PasteleriaMaui.Helpers
{
    public static class NavigationHelper
    {
        /// <summary>
        /// Navega hacia atrás de forma segura tanto en rutas de Shell como en pilas PushAsync.
        /// </summary>
        public static async Task VolverAsync(Page page, bool popToRoot = false)
        {
            if (popToRoot && Shell.Current?.Navigation != null)
            {
                await Shell.Current.Navigation.PopToRootAsync();
                return;
            }

            if (page.Navigation != null && page.Navigation.NavigationStack.Count > 1)
            {
                await page.Navigation.PopAsync();
                return;
            }

            if (Shell.Current != null)
            {
                await Shell.Current.GoToAsync("..");
            }
        }
    }
}
