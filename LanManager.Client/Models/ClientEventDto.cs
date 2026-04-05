using LanManager.Data.DTOs;
namespace LanManager.Client.Models;
public class ClientEventDto : EventDto
{
    public ImageSource? ImageFromBase64 { get; set; }
}
