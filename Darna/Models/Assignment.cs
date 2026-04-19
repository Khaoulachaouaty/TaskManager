using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Darna.Models
{
    public enum AssignmentStatus
    {
        Pending = 1,
        Completed = 2,
        Late = 3
    }

    public class Assignment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TaskItemId { get; set; }

        [Required]
        public string UserId { get; set; }  

        public DateTime AssignedDate { get; set; } = DateTime.Now;

        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? CompletedDate { get; set; }

        public AssignmentStatus Status { get; set; } = AssignmentStatus.Pending;

        public int PointsEarned { get; set; } = 0;

        [ForeignKey("TaskItemId")]
        public virtual TaskItem TaskItem { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        public void Complete()
        {
            Status = AssignmentStatus.Completed;
            CompletedDate = DateTime.Now;
            PointsEarned = TaskItem?.Points ?? 0;
            if (User != null)
            {
                User.AddPoints(PointsEarned);
            }
        }

        public bool IsOverdue()
        {
            return Status != AssignmentStatus.Completed && DueDate < DateTime.Now;
        }
    }
}