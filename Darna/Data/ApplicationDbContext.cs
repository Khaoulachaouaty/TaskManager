using Darna.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Darna.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Household> Households { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<TaskItem> TaskItems { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<Reward> Rewards { get; set; }
        public DbSet<MemberPurchase> MemberPurchases { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Index unique sur AccessCode
            builder.Entity<Household>()
                .HasIndex(h => h.AccessCode)
                .IsUnique();

            // Relations avec NoAction pour éviter les cascades multiples
            builder.Entity<User>()
                .HasOne(u => u.Household)
                .WithMany(h => h.Members)
                .HasForeignKey(u => u.HouseholdId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Category>()
                .HasOne(c => c.Household)
                .WithMany(h => h.Categories)
                .HasForeignKey(c => c.HouseholdId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<TaskItem>()
                .HasOne(t => t.Household)
                .WithMany(h => h.Tasks)
                .HasForeignKey(t => t.HouseholdId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<TaskItem>()
                .HasOne(t => t.Category)
                .WithMany(c => c.Tasks)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Reward>()
                .HasOne(r => r.Household)
                .WithMany(h => h.Rewards)
                .HasForeignKey(r => r.HouseholdId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Assignment>()
                .HasOne(a => a.User)
                .WithMany(u => u.Assignments)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Assignment>()
                .HasOne(a => a.TaskItem)
                .WithMany(t => t.Assignments)
                .HasForeignKey(a => a.TaskItemId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<MemberPurchase>()
                .HasOne(mp => mp.User)
                .WithMany(u => u.Purchases)
                .HasForeignKey(mp => mp.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<MemberPurchase>()
                .HasOne(mp => mp.Reward)
                .WithMany(r => r.Purchases)
                .HasForeignKey(mp => mp.RewardId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Household>()
                .HasOne(h => h.CreatedByUser)
                .WithMany()
                .HasForeignKey(h => h.CreatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}