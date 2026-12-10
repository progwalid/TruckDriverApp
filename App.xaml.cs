using TruckDriverApp.Services;

namespace TruckDriverApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        AppSettings.Apply();   // langue + aspect (clair / sombre) mémorisés
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // Camion animé, puis la liste des mois
        return new Window(new Views.SplashPage());
    }

    // Page racine : liste des mois dans une barre de navigation verte
    public static NavigationPage BuildRoot()
    {
        var home = new Views.HomePage();
        home.Title = Loc.T(home.Title);

        var nav = new NavigationPage(home)
        {
            BarBackgroundColor = Color.FromArgb("#0B8A50"),
            BarTextColor = Colors.White,
            FlowDirection = Loc.IsArabic ? FlowDirection.RightToLeft : FlowDirection.LeftToRight
        };

        // Les titres des pages suivantes sont traduits au moment où elles s'ouvrent
        nav.Pushed += (s, e) =>
        {
            if (e.Page != null && !string.IsNullOrEmpty(e.Page.Title))
            {
                e.Page.Title = Loc.T(e.Page.Title);
            }
        };
        return nav;
    }

    // Reconstruit toute l'interface (après un changement de langue ou d'aspect)
    public static async Task RestartAsync(bool openSettings)
    {
        var window = Current?.Windows.FirstOrDefault();
        if (window == null) return;

        var nav = BuildRoot();
        window.Page = nav;
        if (openSettings) await nav.PushAsync(new Views.SettingsPage(), false);
    }
}
