using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HW23.Models;
using Microsoft.CodeAnalysis;

namespace HW23.Controllers
{
    public class AnimalDbContext:DbContext
    {
        public DbSet<Animal> Animals { get; set; }
        public DbSet<Adopter> Adopters { get; set; }
        public DbSet<AdoptionRecord> AdoptionRecords { get; set; }
        public DbSet<Poster> Posters { get; set; }
        public DbSet<Donation> Donations { get; set; }

       
        public AnimalDbContext(DbContextOptions<AnimalDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        { // Define primary keys
            modelBuilder.Entity<Animal>().HasKey(a => a.AnimalID);
            modelBuilder.Entity<Adopter>().HasKey(a => a.AdopterId);
            modelBuilder.Entity<AdoptionRecord>().HasKey(ar => ar.AdoptionId);
            modelBuilder.Entity<Poster>().HasKey(p => p.Id);
            modelBuilder.Entity<Donation>().HasKey(d => d.DonationsID);

            

            modelBuilder.Entity<Animal>()
             .HasOne(a => a.Poster)
             .WithMany()
             .HasForeignKey(a => a.PosterID);


            // Relationship between AdoptionRecord and Adopter (Many-to-One)
            modelBuilder.Entity<AdoptionRecord>()
                .HasOne(ar => ar.Adopter)
                .WithMany()
                .HasForeignKey(ar => ar.AdopterId);

            // Relationship between AdoptionRecord and Animal (Many-to-One)
            modelBuilder.Entity<AdoptionRecord>()
                .HasOne(ar => ar.Animal)
                .WithMany()
                .HasForeignKey(ar => ar.AnimalId);

            // Specify column types

            // For example, setting a column type for animal weight as decimal(5, 2)
            modelBuilder.Entity<Animal>()
                .Property(a => a.AnimalWeight)
                .HasColumnType("decimal(5, 2)");

            modelBuilder.Entity<Donation>()
       .Property(d => d.CurrentAmount)
       .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<Donation>()
                .Property(d => d.EndAmount)
                .HasColumnType("decimal(18, 2)");

            // Add other entity configurations as needed
            modelBuilder.Entity<Animal>()
        .HasMany(a => a.AdoptionRecords)
        .WithOne(ar => ar.Animal)
        .HasForeignKey(ar => ar.AnimalId);


            modelBuilder.Entity<AdoptionRecord>()
                .HasOne(ar => ar.Adopter)
                .WithMany(a => a.AdoptionRecords)
                .HasForeignKey(ar => ar.AdopterId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
