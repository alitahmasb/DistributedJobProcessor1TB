namespace MyWorkerService.DAL.Models
{
    public class Job
    {
        public long Id { get; set; }
        public string Status { get; set; } = string.Empty; // Sending | Pending | Completed | Error
        public Guid? Message { get; set; }                // Worker GUID
        public DateTime? ClaimedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? Payload { get; set; }
    }
}
