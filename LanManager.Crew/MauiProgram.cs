using LanManager.Crew.HttpClients;
using LanManager.Crew.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;
using ZXing.Net.Maui.Controls;

namespace LanManager.Crew;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
            .UseBarcodeReader()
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
            // devtunnel login - VS Account
            // devtunnel token devtunnel-public-ee9e0e4f.uks1 --scopes connect
            client.DefaultRequestHeaders.Add("X-Tunnel-Authorization", "tunnel " + builder.Configuration.GetValue("TunnelToken", ""));
            client.BaseAddress = new Uri("https://w9h7vt88-7528.euw.devtunnels.ms/");
        });
        builder.Services.AddHttpClient<GameVilleContestantHttpClient>(client =>
        {
            client.DefaultRequestHeaders.Add("X-Tunnel-Authorization", "tunnel " + builder.Configuration.GetValue("TunnelToken", ""));
            client.BaseAddress = new Uri("https://w9h7vt88-7528.euw.devtunnels.ms/");
        }).AddHttpMessageHandler<AuthHandler>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
