using BoardsGameManagment.Entitis;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BoardsGameManagment
{
    public class AppDbContext : DbContext
    {
        private readonly string _connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=EfCore;";
        public DbSet<Games> Games { get; set; }
        public DbSet<Members> Members { get; set; }
        public DbSet<Sessions> Sessions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Games>(entity =>
            {
                entity.Property(g => g.Title)
                .IsRequired()
                .HasMaxLength(100);

                entity.HasCheckConstraint(
                    "CK_Games_Players", 
                    "MinPlayers > 0 " +
                    "AND MinPlayers <= MaxPlayers");

                entity.HasMany(g => g.Sessions)
                .WithOne(s => s.Game).HasForeignKey(s => s.GameId);

            });

            modelBuilder.Entity<Members>(entity =>
            {
                entity.Property(m => m.JoinDate)
                .HasColumnType("date");
            });

            modelBuilder.Entity<Sessions>(entity =>
            {
                entity.Property(s => s.Date).HasColumnType("date");
            });

            modelBuilder.Entity<Members>()
                .HasMany(m => m.Sessions)
                .WithMany(s => s.Members)
                .UsingEntity(j => j.ToTable("MemberSessions"));
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_connectionString);
        }
    }
}
