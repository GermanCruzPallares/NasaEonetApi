namespace EonetModelApi.Models
{
    public class Event
    {
        public required string EventId { get; set; } 
        public required string EventDate { get; set; }
        public bool IsActive { get; set; }
    }
}