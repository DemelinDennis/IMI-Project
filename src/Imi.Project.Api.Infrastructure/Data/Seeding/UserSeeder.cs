using Imi.Project.Api.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Imi.Project.Api.Infrastructure.Data.Seeding
{
    public class UserSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            const string password = "Wachtwoord123";
            User[] users = new User[] {
            new User { Id = Guid.Parse("00000000-0000-0000-0000-000000000001"), Name = "Doe", FirstName = "Dennis", UserName = "Dennis", UserType= "Admin"},
            new User { Id = Guid.Parse("00000000-0000-0000-0000-000000000002"), Name = "Doe", FirstName = "Ariane", UserName = "Ariane",  UserType = "User" },
            new User { Id = Guid.Parse("00000000-0000-0000-0000-000000000003"), Name = "Carroll", FirstName = "Voilet", UserName = "Carroll",  UserType = "User" },
            new User { Id = Guid.Parse("00000000-0000-0000-0000-000000000004"), Name = "Lawson", FirstName = "Nala", UserName = "Lawson",  UserType = "User" },
            new User { Id = Guid.Parse("00000000-0000-0000-0000-000000000005"), Name = "Lowry", FirstName = "Ed", UserName = "Lowry",  UserType = "User" },
            new User { Id = Guid.Parse("00000000-0000-0000-0000-000000000006"), Name = "Prosser", FirstName = "Kylan", UserName = "Prosser",  UserType = "User" },
            new User { Id = Guid.Parse("00000000-0000-0000-0000-000000000007"), Name = "Worthington", FirstName = "Evan", UserName = "Worthington",  UserType = "User" },
            new User { Id = Guid.Parse("00000000-0000-0000-0000-000000000008"), Name = "Ferry", FirstName = "Finlay", UserName = "Ferry",  UserType = "User" },
            new User { Id = Guid.Parse("00000000-0000-0000-0000-000000000009"), Name = "Suarez", FirstName = "Maiya", UserName = "Suarez",  UserType = "User" },
            new User { Id = Guid.Parse("00000000-0000-0000-0000-000000000010"), Name = "Mcleod", FirstName = "Haley", UserName = "Mcleod",  UserType = "User" },
            new User { Id = Guid.Parse("00000000-0000-0000-0000-000000000011"), Name = "Healy", FirstName = "Niko", UserName = "Healy",  UserType = "User" },
            new User { Id = Guid.Parse("00000000-0000-0000-0000-000000000012"), Name = "Power", FirstName = "Vinnie", UserName = "Power",  UserType = "User" },
            new User { Id = Guid.Parse("00000000-0000-0000-0000-000000000013"), Name = "Humairaa", FirstName = "Medina", UserName = "Medina",  UserType = "User" },
            new User { Id = Guid.Parse("00000000-0000-0000-0000-000000000014"), Name = "Boone", FirstName = "Nicholas", UserName = "Boone",  UserType = "User" }
        };
            
            IPasswordHasher<User> passwordHasher = new PasswordHasher<User>();

            //Hash password
            foreach(User user in users)
            {
                user.PasswordHash = passwordHasher.HashPassword(user, password);
            }

            //Add to db
            foreach (User user in users)
            {
                modelBuilder.Entity<User>().HasData(user);
            }
            
        }
    }
}
