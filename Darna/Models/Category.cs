using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Darna.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de la catégorie est requis")]
        [StringLength(50)]
        [Display(Name = "Nom")]
        public string Name { get; set; }

        [StringLength(200)]
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Icône")]
        public string Icon { get; set; } = "📋";

        [Required]
        public int HouseholdId { get; set; }

        [ForeignKey("HouseholdId")]
        public virtual Household Household { get; set; }

        // Navigation
        public virtual ICollection<TaskItem> Tasks { get; set; }
    }
}