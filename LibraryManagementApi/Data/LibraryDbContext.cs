using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.Data.Entity;
using LibraryManagementApi.Models;

namespace LibraryManagementApi.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext() : base("LibraryDbConnection")
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>()
                .Property(b => b.Title)
                .IsUnicode(true);

            modelBuilder.Entity<Member>()
                .Property(m => m.FullName)
                .IsUnicode(true);
        }
    }
}