var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.LanManager_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.LanManager_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

//Add tunnel
var publicDevTunnel = builder.AddDevTunnel("devtunnel-public")
    .WithAnonymousAccess()
    .WithReference(apiService.GetEndpoint("https"));

//Register MAUI Apps
//var mauiAdmin = builder.AddMauiProject("gamevillecontestant-admin", "../GameVilleContestant.Admin/GameVilleContestant.Admin.csproj");
//var mauiClient = builder.AddMauiProject("gamevillecontestant-client", "../GameVilleContestant.Client/GameVilleContestant.Client.csproj");

//mauiAdmin.AddWindowsDevice()
//    .WithReference(apiService)
//    .WaitFor(apiService);

//mauiClient.AddWindowsDevice()
//    .WithReference(apiService)
//    .WaitFor(apiService);

//mauiAdmin.AddAndroidEmulator()
//    .WithOtlpDevTunnel() // Required for OpenTelemetry data collection
//    .WithReference(apiService, publicDevTunnel);

//mauiClient.AddAndroidEmulator()
//    .WithOtlpDevTunnel() // Required for OpenTelemetry data collection
//    .WithReference(apiService, publicDevTunnel);

//mauiClient.AddWindowsDevice()
//    .WithReference(apiService)
//    .WaitFor(apiService);

//mauiClient.AddAndroidEmulator()
//    .WithOtlpDevTunnel() // Required for OpenTelemetry data collection
//    .WithReference(apiService, publicDevTunnel);

builder.Build().Run();
