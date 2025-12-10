using Imi.Project.Api.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Imi.Project.Api.Infrastructure.Data.Seeding
{
    public class AuthorSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Author>().HasData(new Author { Id = Guid.Parse("00000000-0000-0000-0000-000000000001"), Name = "Doe", FirstName = "John", Nationality ="BE", Sex = "Male" });
            modelBuilder.Entity<Author>().HasData(new Author { Id = Guid.Parse("00000000-0000-0000-0000-000000000002"), Name = "Doe", FirstName = "Jane", Nationality = "BE", Sex = "Female" });
            modelBuilder.Entity<Author>().HasData(new Author { Id = Guid.Parse("00000000-0000-0000-0000-000000000003"), Name = "Herbie", FirstName = "Philips", Nationality = "BE", Sex = "Male" });
            modelBuilder.Entity<Author>().HasData(new Author { Id = Guid.Parse("00000000-0000-0000-0000-000000000004"), Name = "Sian", FirstName = "Brooks", Nationality = "BE", Sex = "Female" });
            modelBuilder.Entity<Author>().HasData(new Author { Id = Guid.Parse("00000000-0000-0000-0000-000000000005"), Name = "Ronaldo", FirstName = "Bullock", Nationality = "BE", Sex = "Male" });
            modelBuilder.Entity<Author>().HasData(new Author { Id = Guid.Parse("00000000-0000-0000-0000-000000000006"), Name = "Tatiana", FirstName = "Burke", Nationality = "BE", Sex = "Female" });
            modelBuilder.Entity<Author>().HasData(new Author { Id = Guid.Parse("00000000-0000-0000-0000-000000000007"), Name = "Aiden", FirstName = "Crossley", Nationality = "BE", Sex = "Male" });
            modelBuilder.Entity<Author>().HasData(new Author { Id = Guid.Parse("00000000-0000-0000-0000-000000000008"), Name = "Mujtaba", FirstName = "Ballard", Nationality = "BE", Sex = "Female" });
            modelBuilder.Entity<Author>().HasData(new Author { Id = Guid.Parse("00000000-0000-0000-0000-000000000009"), Name = "Macey", FirstName = "Callahan", Nationality = "BE", Sex = "Male" });
            modelBuilder.Entity<Author>().HasData(new Author { Id = Guid.Parse("00000000-0000-0000-0000-000000000010"), Name = "Ritchie", FirstName = "Millington", Nationality = "BE", Sex = "Male" });
            modelBuilder.Entity<Author>().HasData(new Author { Id = Guid.Parse("00000000-0000-0000-0000-000000000011"), Name = "Monique", FirstName = "Hook", Nationality = "BE", Sex = "Female" });
            modelBuilder.Entity<Author>().HasData(new Author { Id = Guid.Parse("00000000-0000-0000-0000-000000000012"), Name = "Hattie", FirstName = "Akhtar", Nationality = "BE", Sex = "Female" });
            modelBuilder.Entity<Author>().HasData(new Author { Id = Guid.Parse("00000000-0000-0000-0000-000000000013"), Name = "Oskar", FirstName = "Vinson", Nationality = "BE", Sex = "Male" });
            modelBuilder.Entity<Author>().HasData(new Author { Id = Guid.Parse("00000000-0000-0000-0000-000000000014"), Name = "Gaia", FirstName = "Winters", Nationality = "BE", Sex = "Female" });
            modelBuilder.Entity<Author>().HasData(new Author { Id = Guid.Parse("00000000-0000-0000-0000-000000000015"), Name = "Devan", FirstName = "John", Nationality = "BE", Sex = "Male" });
        }
    }
}
