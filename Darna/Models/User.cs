using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace Darna.Models
{
    public class User : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int TotalPoints { get; set; } = 0;
        public int? HouseholdId { get; set; }

        // Navigation properties - AJOUTER CES LIGNES
        public virtual Household Household { get; set; }
        public virtual ICollection<Assignment> Assignments { get; set; }
        public virtual ICollection<MemberPurchase> Purchases { get; set; }

        // Propriété calculée
        public string FullName => $"{FirstName} {LastName}";

        // Méthodes
        public void AddPoints(int points)
        {
            TotalPoints += points;
        }

        public bool RemovePoints(int points)
        {
            if (TotalPoints >= points)
            {
                TotalPoints -= points;
                return true;
            }
            return false;
        }
    }
}