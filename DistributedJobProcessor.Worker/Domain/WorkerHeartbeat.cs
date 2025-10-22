namespace MyWorkerService.DAL.Models
{
    public class WorkerHeartbeat
    {
        public Guid WorkerId { get; set; }
        public string ContainerName { get; set; } = string.Empty;
        public DateTime LastBeat { get; set; }
    }
}
