using Microsoft.Extensions.DependencyInjection;

namespace LanManager.CrewApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

        protected override void OnStart()
        {
            base.OnStart();
            Task.Run(async () =>
            {
                var token = await SecureStorage.GetAsync("auth_token");
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (!string.IsNullOrEmpty(token))
                        Shell.Current.GoToAsync("///MainPage");
                    else
                        Shell.Current.GoToAsync("///LoginPage");
                });
            });
        }
    }
}