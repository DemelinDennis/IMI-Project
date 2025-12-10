using Imi.Project.Api.Core.Entities;
using Imi.Project.Api.Infrastructure.Data.Seeding;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Imi.Project.Api.Infrastructure.Data
{
    public class BookDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserBook> UserBooks { get; set; }

        public BookDbContext(DbContextOptions<BookDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Veel op Veel            
            modelBuilder.Entity<UserBook>()
                .ToTable("UserBook")
                .HasKey(ag => new { ag.BookId, ag.UserId });
            modelBuilder.Entity<UserBook>()
                .HasOne(ag => ag.Book)
                .WithMany(g => g.UserBooks)
                .HasForeignKey(ag => ag.BookId);
            modelBuilder.Entity<UserBook>()
                .HasOne(ag => ag.User)
                .WithMany(a => a.UserBooks)
                .HasForeignKey(ag => ag.UserId);

            
            AuthorSeeder.Seed(modelBuilder);
            CategorySeeder.Seed(modelBuilder);
            BookSeeder.Seed(modelBuilder);
            UserSeeder.Seed(modelBuilder);
            UserBookSeeder.Seed(modelBuilder);

        }
    }
}
