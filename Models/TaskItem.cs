namespace future.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        // Org reference (organization this task belongs to)
        public int OrgId { get; set; }

        // User who owns/created the task
        public int OwnerId { get; set; }

        // Title of the task
        public string Title { get; set; }

        // Status of the task (enum)
        public TaskStatus Status { get; set; }

        // Priority of the task (enum)
        public TaskPriority Priority { get; set; }

        // Tags - store as comma-separated string
        public string Tags { get; set; }

        // Due date (nullable)
        public DateTime? DueDate { get; set; }

        // Timestamps
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    // ----- ENUMS -----

    public enum TaskStatus
    {
        Pending = 0,
        InProgress = 1,
        Completed = 2,
        Canceled = 3
    }

    public enum TaskPriority
    {
        Low = 0,
        Medium = 1,
        High = 2,
        Critical = 3
    }
}

