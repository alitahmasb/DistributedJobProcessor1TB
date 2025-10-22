namespace MyWorkerService.DAL.Models
{
    public class JobLog
    {
        public long Id { get; set; }
        public long JobId { get; set; }
        public Guid WorkerId { get; set; }
        public string ContainerName { get; set; } = string.Empty;
        public DateTime TakenAt { get; set; }
    }
}
