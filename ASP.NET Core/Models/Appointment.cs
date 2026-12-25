namespace ASP.NET_Core.Models;

public class Appointment {
    public string Text { get; set; }
    public string StartDate { get; set; }
    public string EndDate { get; set; }
    public bool AllDay { get; set; }
}
