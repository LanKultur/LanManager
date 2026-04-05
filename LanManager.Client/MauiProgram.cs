using LanManager.Client.HttpClients;
using LanManager.Client.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;

namespace LanManager.Client
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            //Add service defaults
            builder.AddServiceDefaults();

            //Add HttpClients
            builder.Services.AddTransient<AuthHandler>();
            builder.Services.AddHttpClient<AuthClient>(client =>
            {
                // Token generated with
                // devtunnel login // VS Account
                // devtunnel token devtunnel-public-404a0fef.uks1 --scopes connect
                client.DefaultRequestHeaders.Add("X-Tunnel-Authorization", "tunnel " + builder.Configuration.GetValue("TunnelToken", ""));
                client.BaseAddress = new Uri("https://slf708x8-7528.uks1.devtunnels.ms");
            });
            builder.Services.AddHttpClient<LanManagerHttpClient>(client =>
            {
                client.DefaultRequestHeaders.Add("X-Tunnel-Authorization", "tunnel " + builder.Configuration.GetValue("TunnelToken", ""));
                client.BaseAddress = new Uri("https://slf708x8-7528.uks1.devtunnels.ms");
            }).AddHttpMessageHandler<AuthHandler>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
