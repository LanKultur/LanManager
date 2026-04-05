using LanManager.Data.DTOs.Attendees;
using LanManager.Data.Models;

namespace LanManager.Client.Models;

public class ClientAttendees : AttendeeDto
{
    public ImageSource? EntryCode { get; set; }

}
