using lab3.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace lab3.Infrastructure
{ 
  public class Lab3Context : DbContext
{
    public DbSet<PersonModel> People => Set<PersonModel>();
    public DbSet<MemberModel> Members => Set<MemberModel>();
    public DbSet<LibrarianModel> Librarians => Set<LibrarianModel>();
    public DbSet<BookModel> Books => Set<BookModel>();
    public DbSet<LoanModel> Loans => Set<LoanModel>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite("Data Source=lab3.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // TPT
        modelBuilder.Entity<PersonModel>().ToTable("People");
        modelBuilder.Entity<MemberModel>().ToTable("Members");
        modelBuilder.Entity<LibrarianModel>().ToTable("Librarians");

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
