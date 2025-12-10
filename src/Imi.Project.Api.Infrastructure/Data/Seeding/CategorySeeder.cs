using Imi.Project.Api.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Imi.Project.Api.Infrastructure.Data.Seeding
{
    public class CategorySeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(new Category { Id = Guid.Parse("00000000-0000-0000-0000-000000000001"), CategoryName = "Fantasy" });
            modelBuilder.Entity<Category>().HasData(new Category { Id = Guid.Parse("00000000-0000-0000-0000-000000000002"), CategoryName = "Educational" });
            modelBuilder.Entity<Category>().HasData(new Category { Id = Guid.Parse("00000000-0000-0000-0000-000000000003"), CategoryName = "Fictie" });
            modelBuilder.Entity<Category>().HasData(new Category { Id = Guid.Parse("00000000-0000-0000-0000-000000000004"), CategoryName = "Non-fictie" });
            modelBuilder.Entity<Category>().HasData(new Category { Id = Guid.Parse("00000000-0000-0000-0000-000000000005"), CategoryName = "Adventure" });
            modelBuilder.Entity<Category>().HasData(new Category { Id = Guid.Parse("00000000-0000-0000-0000-000000000006"), CategoryName = "Drama" });
            modelBuilder.Entity<Category>().HasData(new Category { Id = Guid.Parse("00000000-0000-0000-0000-000000000007"), CategoryName = "Manga" });
            modelBuilder.Entity<Category>().HasData(new Category { Id = Guid.Parse("00000000-0000-0000-0000-000000000008"), CategoryName = "Action" });
            modelBuilder.Entity<Category>().HasData(new Category { Id = Guid.Parse("00000000-0000-0000-0000-000000000009"), CategoryName = "Comedy" });
            modelBuilder.Entity<Category>().HasData(new Category { Id = Guid.Parse("00000000-0000-0000-0000-000000000010"), CategoryName = "Romance" });
            modelBuilder.Entity<Category>().HasData(new Category { Id = Guid.Parse("00000000-0000-0000-0000-000000000011"), CategoryName = "History" });
        }
    }
}
