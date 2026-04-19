using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Darna.Models
{
    public enum TaskItemStatus
    {
        [Display(Name = "À faire")]
        Pending = 1,
        [Display(Name = "Terminée")]
        Completed = 2,
        [Display(Name = "En retard")]
        Late = 3
    }

    public class TaskItem
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est requis")]
        [StringLength(100)]
        [Display(Name = "Titre")]
        public string Title { get; set; }

        [StringLength(500)]
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Range(1, 100)]
        [Display(Name = "Points")]
        public int Points { get; set; } = 10;

        [Display(Name = "Statut")]
        public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;

        [DataType(DataType.Date)]
        [Display(Name = "Date limite")]
        public DateTime? DueDate { get; set; }

        // Clés étrangères
        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int HouseholdId { get; set; }

        // NOUVEAU : Assignation à un utilisateur
        [Display(Name = "Assigné à")]
        public string AssignedToUserId { get; set; }

        // Navigation properties
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        [ForeignKey("HouseholdId")]
        public virtual Household Household { get; set; }

        [ForeignKey("AssignedToUserId")]
        public virtual User AssignedToUser { get; set; }

        public virtual ICollection<Assignment> Assignments { get; set; }
    }
}