using Imi.Project.Api.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Imi.Project.Api.Infrastructure.Data.Seeding
{
    public class BookSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().HasData(new Book { Id = Guid.Parse("00000000-0000-0000-0000-000000000001"), AmountPages = 200, ReleaseDate = DateTime.ParseExact("14-01-2010", "dd-MM-yyyy", null), Titel = "Grijze Jager", CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000001"), AuthorId = Guid.Parse("00000000-0000-0000-0000-000000000002") });
            modelBuilder.Entity<Book>().HasData(new Book { Id = Guid.Parse("00000000-0000-0000-0000-000000000002"), AmountPages = 120, ReleaseDate = DateTime.ParseExact("17-05-2018", "dd-MM-yyyy", null), Titel = "Javascript For Beginners", CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000002"), AuthorId = Guid.Parse("00000000-0000-0000-0000-000000000001") });
            modelBuilder.Entity<Book>().HasData(new Book { Id = Guid.Parse("00000000-0000-0000-0000-000000000003"), AmountPages = 140, ReleaseDate = DateTime.ParseExact("13-03-2014", "dd-MM-yyyy", null), Titel = "Aliens", CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000003"), AuthorId = Guid.Parse("00000000-0000-0000-0000-000000000003") });
            modelBuilder.Entity<Book>().HasData(new Book { Id = Guid.Parse("00000000-0000-0000-0000-000000000004"), AmountPages = 173, ReleaseDate = DateTime.ParseExact("14-04-2014", "dd-MM-yyyy", null), Titel = "Africa", CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000004"), AuthorId = Guid.Parse("00000000-0000-0000-0000-000000000004") });
            modelBuilder.Entity<Book>().HasData(new Book { Id = Guid.Parse("00000000-0000-0000-0000-000000000005"), AmountPages = 90, ReleaseDate = DateTime.ParseExact("14-04-2014", "dd-MM-yyyy", null), Titel = "The great adventure", CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000005"), AuthorId = Guid.Parse("00000000-0000-0000-0000-000000000005") });
            modelBuilder.Entity<Book>().HasData(new Book { Id = Guid.Parse("00000000-0000-0000-0000-000000000006"), AmountPages = 134, ReleaseDate = DateTime.ParseExact("15-05-2015", "dd-MM-yyyy", null), Titel = "Romeo and Julia", CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000006"), AuthorId = Guid.Parse("00000000-0000-0000-0000-000000000006") });
            modelBuilder.Entity<Book>().HasData(new Book { Id = Guid.Parse("00000000-0000-0000-0000-000000000007"), AmountPages = 205, ReleaseDate = DateTime.ParseExact("16-06-2016", "dd-MM-yyyy", null), Titel = "I will eat your pancreas", CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000007"), AuthorId = Guid.Parse("00000000-0000-0000-0000-000000000007") });
            modelBuilder.Entity<Book>().HasData(new Book { Id = Guid.Parse("00000000-0000-0000-0000-000000000008"), AmountPages = 138, ReleaseDate = DateTime.ParseExact("17-07-2017", "dd-MM-yyyy", null), Titel = "James Bond", CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000008"), AuthorId = Guid.Parse("00000000-0000-0000-0000-000000000008") });
            modelBuilder.Entity<Book>().HasData(new Book { Id = Guid.Parse("00000000-0000-0000-0000-000000000009"), AmountPages = 50, ReleaseDate = DateTime.ParseExact("18-08-2018", "dd-MM-yyyy", null), Titel = "Mr.Bean", CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000009"), AuthorId = Guid.Parse("00000000-0000-0000-0000-000000000009") });
            modelBuilder.Entity<Book>().HasData(new Book { Id = Guid.Parse("00000000-0000-0000-0000-000000000010"), AmountPages = 350, ReleaseDate = DateTime.ParseExact("19-09-2019", "dd-MM-yyyy", null), Titel = "The Kiss", CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000010"), AuthorId = Guid.Parse("00000000-0000-0000-0000-000000000010") });
            modelBuilder.Entity<Book>().HasData(new Book { Id = Guid.Parse("00000000-0000-0000-0000-000000000011"), AmountPages = 410, ReleaseDate = DateTime.ParseExact("05-11-2009", "dd-MM-yyyy", null), Titel = "World War 2", CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000011"), AuthorId = Guid.Parse("00000000-0000-0000-0000-000000000011") });
            modelBuilder.Entity<Book>().HasData(new Book { Id = Guid.Parse("00000000-0000-0000-0000-000000000012"), AmountPages = 400, ReleaseDate = DateTime.ParseExact("01-06-2005", "dd-MM-yyyy", null), Titel = "World War 1", CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000011"), AuthorId = Guid.Parse("00000000-0000-0000-0000-000000000012") });
        }
    }
}
