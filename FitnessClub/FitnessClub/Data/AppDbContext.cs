using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FitnessClub.Entities;

namespace FitnessClub.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Client> Clients { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<MembershipType> MembershipTypes { get; set; }
        public DbSet<Membership> Memberships { get; set; }
        public DbSet<FitnessClass> FitnessClasses { get; set; }
        public DbSet<Visit> Visits { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=FitnessClubDb;Username=postgres;Password=lovelol089");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Связь Membership -> Client
            modelBuilder.Entity<Membership>()
                .HasOne<Client>()
                .WithMany()
                .HasForeignKey(m => m.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            // Связь Membership -> MembershipType
            modelBuilder.Entity<Membership>()
                .HasOne<MembershipType>()
                .WithMany()
                .HasForeignKey(m => m.MembershipTypeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Связь Visit -> Client
            modelBuilder.Entity<Visit>()
                .HasOne<Client>()
                .WithMany()
                .HasForeignKey(v => v.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            // Связь Visit -> FitnessClass
            modelBuilder.Entity<Visit>()
                .HasOne<FitnessClass>()
                .WithMany()
                .HasForeignKey(v => v.ClassId)
                .OnDelete(DeleteBehavior.Cascade);

            // Связь FitnessClass -> Trainer
            modelBuilder.Entity<FitnessClass>()
                .HasOne<Trainer>()
                .WithMany()
                .HasForeignKey(f => f.TrainerId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}