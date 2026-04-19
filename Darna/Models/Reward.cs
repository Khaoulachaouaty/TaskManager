using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Darna.Models
{
    public enum RewardType
    {
        [Display(Name = "🃏 Joker")]
        Joker = 1,
        [Display(Name = "🎁 Cadeau")]
        Cadeau = 2,
        [Display(Name = "👑 Privilège")]
        Privilege = 3,
        [Display(Name = "⭐ Bonus")]
        Bonus = 4
    }

    public class Reward
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        [StringLength(100)]
        [Display(Name = "Nom")]
        public string Name { get; set; }

        [StringLength(500)]
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Required]
        [Range(1, 500)]
        [Display(Name = "Coût (points)")]
        public int Cost { get; set; }

        [Range(0, 999)]
        [Display(Name = "Stock")]
        public int Stock { get; set; } = 10;

        [Display(Name = "Icône")]
        public string Icon { get; set; } = "🎁";

        [Display(Name = "Type")]
        public RewardType Type { get; set; }

        [Required]
        public int HouseholdId { get; set; }

        [ForeignKey("HouseholdId")]
        public virtual Household Household { get; set; }

        // Navigation
        public virtual ICollection<MemberPurchase> Purchases { get; set; }

        // Méthodes
        public bool IsInStock() => Stock > 0;

        public void DecreaseStock()
        {
            if (Stock > 0) Stock--;
        }
    }
}