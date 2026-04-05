using LanManager.CrewApp.Views;

namespace LanManager.CrewApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("LoginPage", typeof(LoginPage));
            Routing.RegisterRoute("MainPage", typeof(MainPage));
            Routing.RegisterRoute("ScanAttendee", typeof(ScanAttendee));
            Routing.RegisterRoute("LastScannedAttendee", typeof(LastScannedAttendee));
        }
    }
}
