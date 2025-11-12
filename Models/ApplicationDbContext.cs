using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Zain_Elhilaly.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Zain_Elhilaly.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets for all entities
        public DbSet<Property> Properties { get; set; }
        public DbSet<Developer> Developers { get; set; }
        public DbSet<PropertyImage> PropertyImages { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<Contact> Contacts { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure entity relationships and constraints

            // Property - Developer (Many-to-One)
            builder.Entity<Property>()
                .HasOne(p => p.Developer)
                .WithMany(d => d.Properties)
                .HasForeignKey(p => p.DeveloperId)
                .OnDelete(DeleteBehavior.Restrict);

            // Property - PropertyImages (One-to-Many)
            builder.Entity<PropertyImage>()
                .HasOne(pi => pi.Property)
                .WithMany(p => p.Images)
                .HasForeignKey(pi => pi.PropertyId)
                .OnDelete(DeleteBehavior.Cascade);

            // Property - Reviews (One-to-Many)
            builder.Entity<Review>()
                .HasOne(r => r.Property)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.PropertyId)
                .OnDelete(DeleteBehavior.Cascade);

            // User - Reviews (One-to-Many)
            builder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Property - Favorites (One-to-Many through Favorite junction)
            builder.Entity<Favorite>()
                .HasOne(f => f.Property)
                .WithMany(p => p.Favorites)
                .HasForeignKey(f => f.PropertyId)
                .OnDelete(DeleteBehavior.Cascade);

            // User - Favorites (One-to-Many through Favorite junction)
            builder.Entity<Favorite>()
                .HasOne(f => f.User)
                .WithMany(u => u.Favorites)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique constraint: User can favorite a property only once
            builder.Entity<Favorite>()
                .HasIndex(f => new { f.UserId, f.PropertyId })
                .IsUnique();

            // Property configurations
            builder.Entity<Property>(entity =>
            {
                entity.Property(p => p.Price)
                      .HasColumnType("decimal(18,2)");

                entity.HasIndex(p => p.Type);
                entity.HasIndex(p => p.Status);
                entity.HasIndex(p => p.Location);
                entity.HasIndex(p => p.Price);
            });

            // Developer configurations
            builder.Entity<Developer>()
                .HasIndex(d => d.Name)
                .IsUnique();

            // PropertyImage configurations
            builder.Entity<PropertyImage>()
                .HasIndex(pi => pi.PropertyId);

            // Review configurations
            builder.Entity<Review>()
                .HasIndex(r => r.PropertyId);

            // BlogPost configurations
            builder.Entity<BlogPost>()
                .HasIndex(bp => bp.PublishDate);

            // Contact configurations
            builder.Entity<Contact>()
                .HasIndex(c => c.SubmittedAt);
        }
    }
}