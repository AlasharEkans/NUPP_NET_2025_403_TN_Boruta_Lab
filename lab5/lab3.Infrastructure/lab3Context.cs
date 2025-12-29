using lab3.Infrastructure.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace lab3.Infrastructure
{
    public class Lab3Context : IdentityDbContext<ApplicationUser>
    {
        public DbSet<BookModel> Books => Set<BookModel>();
        public DbSet<MemberModel> Members => Set<MemberModel>();
        public DbSet<LibrarianModel> Librarians => Set<LibrarianModel>();
        public DbSet<LoanModel> Loans => Set<LoanModel>();

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // Абсолютний шлях до файлу в папці додатка
            var dbPath = Path.Combine(AppContext.BaseDirectory, "library.db");
            options.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<ApplicationUser>()
                .HasOne<MemberModel>()
                .WithOne(m => m.User)
                .HasForeignKey<MemberModel>(m => m.ApplicationUserId);


            modelBuilder.Entity<LoanModel>()
                .HasOne(l => l.Member)
                .WithMany(m => m.Loans)
                .HasForeignKey(l => l.MemberId);

            modelBuilder.Entity<LoanModel>()
                .HasOne(l => l.Book)
                .WithMany(b => b.Loans)
                .HasForeignKey(l => l.BookId);
        }
    }
}