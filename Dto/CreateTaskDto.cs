using future.Models;
using System.ComponentModel.DataAnnotations;

namespace future.Dto
{
    public class CreateTaskDto
    {


        public int OrgId { get; set; }

        [Required]
        public int OwnerId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [Required]
        public Models.TaskStatus Status { get; set; } = Models.TaskStatus.Pending;

        [Required]
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;

        // Optional tags as comma-separated string
        public string Tags { get; set; }

        // Optional due date
        public DateTime? DueDate { get; set; }


    }
}
