using LanManager.Crew.HttpClients;
using Microsoft.Extensions.Logging;
using ZXing.Net.Maui;

namespace LanManager.Crew.Views;

public partial class ScanAttendee : ContentPage
{
    private readonly ILogger<ScanAttendee> _logger;
    public string? BarCodeResult { get; set; }
    private GameVilleContestantHttpClient _httpClient;

    public ScanAttendee(ILogger<ScanAttendee> logger, GameVilleContestantHttpClient httpClient)
	{
		InitializeComponent();
        _logger = logger;
        _httpClient = httpClient;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BarcodeScanning.IsSupported)
        {
            cameraBarcodeReaderView.Options = new BarcodeReaderOptions
            {
                Formats = BarcodeFormats.All,
                AutoRotate = true,
                Multiple = true
            };

            var cameras = await cameraBarcodeReaderView.GetAvailableCameras();
            cameraBarcodeReaderView.SelectedCamera = cameras.FirstOrDefault(x => x.Location == CameraLocation.Rear);
        }
        else
        {
            Result.IsVisible = true;
            Result.Text = "Ingen kamera tilgjengelig";
        }
    }

    protected void BarcodesDetected(object sender, BarcodeDetectionEventArgs e)
    {
        var results = "";
        foreach (var barcode in e.Results)
            results += $"Barcodes: {barcode.Format} -> {barcode.Value}";

        Result.Text = results;
        Result.IsVisible = true;

        BarCodeResult = e.Results.LastOrDefault()?.Value;
        
        _ = RegisterQR(e.Results.LastOrDefault()?.Value.Split('/'));
    }

    private async Task RegisterQR(string[]? qrResults)
    {
        if (qrResults == null) return;

        var qrPath = (qrResults != null && (qrResults?.Length ?? 0) > 0) ? qrResults?.First() : "";
        string[] validPaths = ["Entry", "Exit"];
        if (!validPaths.Contains(qrPath)) return;

        QrActivity.IsVisible = true;
        QrActivity.IsRunning = true;

        var id = qrResults?.Last() ?? "";
        QRAddress.Text = qrPath + " " + id;
        QRAddress.IsVisible = true;

        if (qrPath == "Entry")
        {
            await _httpClient.RegisterAttendeeAtDoor(id);
        }
        else if (qrPath == "Exit")
        {
            await _httpClient.RegisterAttendeeExit(id);
        }

        QrActivity.IsVisible = false;
    }
}