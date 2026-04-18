using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SportsGym.Models;
using System.Collections.Generic;
using System.Reflection.Emit;


namespace SportsGym.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Client> Clients { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<AdminStaff> AdminStaffs { get; set; }
        public DbSet<GymHall> GymHalls { get; set; }
        public DbSet<GroupTraining> GroupTrainings { get; set; }
        public DbSet<IndividualTraining> IndividualTrainings { get; set; }
        public DbSet<GroupTrainingRegistration> GroupTrainingRegistrations { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<IndividualTraining>()
                .HasOne(it => it.Trainer)
                .WithMany(t => t.IndividualTrainings)
                .OnDelete(DeleteBehavior.Restrict);  

            builder.Entity<IndividualTraining>()
                .HasOne(it => it.Client)
                .WithMany(c => c.IndividualTrainings)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<GroupTrainingRegistration>()
                .HasOne(gr => gr.Client)
                .WithMany(c => c.GroupTrainings)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}