using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Darna.Models
{
    public class MemberPurchase
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }  // ← Pas de = string.Empty

        [Required]
        public int RewardId { get; set; }

        public DateTime PurchaseDate { get; set; } = DateTime.Now;

        public int PointsSpent { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("RewardId")]
        public virtual Reward Reward { get; set; }
    }
}