using LanManager.Client.Views;

namespace LanManager.Client;
public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("LoginPage", typeof(LoginPage));
        Routing.RegisterRoute("MainPage", typeof(MainPage));
        Routing.RegisterRoute("EventPage", typeof(EventPage));
        Routing.RegisterRoute("AttendeePage", typeof(AttendeePage));
    }
}
