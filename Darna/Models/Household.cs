using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Darna.Models
{
    public class Household
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public string AccessCode { get; set; }

        public bool IsActive { get; set; } = true;

        public string CreatedByUserId { get; set; }  // ← Pas de = string.Empty

        public virtual User CreatedByUser { get; set; }
        public virtual ICollection<User> Members { get; set; }
        public virtual ICollection<Category> Categories { get; set; }
        public virtual ICollection<TaskItem> Tasks { get; set; }
        public virtual ICollection<Reward> Rewards { get; set; }

        public void GenerateAccessCode()
        {
            AccessCode = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
        }
    }
}