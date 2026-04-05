using BarcodeScanning;
using LanManager.CrewApp.HttpClients;
using LanManager.Data.DTOs.Attendees;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace LanManager.CrewApp.Views;

public partial class ScanAttendee : ContentPage
{
    private readonly ILogger<ScanAttendee> _logger;
    public string? BarCodeResult { get; set; }
    private LanManagerHttpClient _httpClient;

    private AttendeeDto[] Attendees = [];

    private bool IsRegestering = false;

    public ScanAttendee(ILogger<ScanAttendee> logger, LanManagerHttpClient httpClient)
	{
		InitializeComponent();
        _logger = logger;
        _httpClient = httpClient;
	}

    protected override async void OnAppearing()
    {
        await Methods.AskForRequiredPermissionAsync();
        base.OnAppearing();

        string eventId = "E5C9C1E6-C04D-4A61-FA16-08DE917DD2B0";  //await SecureStorage.GetAsync("event-id");

        Attendees = await _httpClient.GetAttendeesAsync(eventId) ?? [];
        cameraView.CameraEnabled = true;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        cameraView.CameraEnabled = false;
    }

    private void CameraView_OnDetectionFinished(object? sender, OnDetectionFinishedEventArg e)
    {
        if (sender == null) return;
        
        if (e.BarcodeResults.Count > 0)
        {
            BarCodeResult = e.BarcodeResults.LastOrDefault()?.RawValue;
            _ = RegisterQR(BarCodeResult?.Split('/'));
        }
    }

    private async Task RegisterQR(string[]? qrResults)
    {
        if (qrResults == null) return;

        var qrPath = (qrResults != null && (qrResults?.Length ?? 0) > 0) ? qrResults?.First() : "";
        string[] validPaths = ["Entry", "Exit"];
        if (!validPaths.Contains(qrPath)) return;
        var id = qrResults?.Last() ?? "";

        if (!Guid.TryParse(id, out Guid guid) || IsRegestering) return;

        var attendee = Attendees.FirstOrDefault(x => x.Id == guid);
        if (attendee == null) return;

        cameraView.CaptureNextFrame = false;

        if (qrPath == "Entry" && (!attendee.RegisteredAtDoor.HasValue || (!attendee.IsRegistered || attendee.RegisteredLeaving.HasValue)))
        {
            IsRegestering = true;
            attendee.IsRegistered = true;
            attendee.RegisteredAtDoor = DateTime.UtcNow;
            attendee.RegisteredLeaving = null;
            await _httpClient.RegisterAttendeeAtDoor(id);
            await Redirect(attendee);
        }
        else if (qrPath == "Exit" && !attendee.RegisteredLeaving.HasValue)
        {
            IsRegestering = true;
            await _httpClient.RegisterAttendeeExit(id);
            attendee.RegisteredLeaving = DateTime.UtcNow;
            await Redirect(attendee);
        }
        else
        {
            cameraView.CaptureNextFrame = true;
        }
    }

    private async Task Redirect(AttendeeDto attendee)
    {
        IsRegestering = false;
        await SecureStorage.SetAsync("attendee", JsonSerializer.Serialize(attendee));
        await Shell.Current.GoToAsync("///LastScannedAttendee");
    }

    private async void BackButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void CameraButton_Clicked(object sender, EventArgs e)
    {
        if (cameraView.CameraFacing == CameraFacing.Back)
            cameraView.CameraFacing = CameraFacing.Front;
        else
            cameraView.CameraFacing = CameraFacing.Back;
    }

    private void TorchButton_Clicked(object sender, EventArgs e)
    {
        if (cameraView.TorchOn)
            cameraView.TorchOn = false;
        else
            cameraView.TorchOn = true;
    }

    private void VibrateButton_Clicked(object sender, EventArgs e)
    {
        if (cameraView.VibrationOnDetected)
            cameraView.VibrationOnDetected = false;
        else
            cameraView.VibrationOnDetected = true;
    }

    private void PauseButton_Clicked(object sender, EventArgs e)
    {
        if (cameraView.PauseScanning)
            cameraView.PauseScanning = false;
        else
            cameraView.PauseScanning = true;
    }

    private void Quality_SelectedIndexChanged(object sender, EventArgs e)
    {
        var picker = (Picker)sender;
        if (picker.SelectedIndex > -1 && picker.SelectedIndex < 5)
            cameraView.CaptureQuality = (CaptureQuality)picker.SelectedIndex;
    }
}