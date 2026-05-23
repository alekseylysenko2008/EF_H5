using EF_H4.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using Microsoft.EntityFrameworkCore;

    public class LibraryContext : DbContext
    {
        public DbSet<Book> Books { get; set; }

        public DbSet<Library> Libraries { get; set; }

        public DbSet<BookIssue> BookIssues { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>()
                .HasKey(b => b.BookId);

            modelBuilder.Entity<Library>()
                .HasKey(l => l.LibraryId);

            modelBuilder.Entity<BookIssue>()
                .HasKey(i => i.IssueId);

            modelBuilder.Entity<BookIssue>()
                .HasOne(i => i.Book)
                .WithMany(b => b.BookIssues)
                .HasForeignKey(i => i.BookId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=DESKTOP-J9RHBMO;
              Database=LibraryDb;
              Integrated Security=True;
              TrustServerCertificate=True");
        }
    }