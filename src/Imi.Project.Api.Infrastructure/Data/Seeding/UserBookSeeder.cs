using Imi.Project.Api.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Imi.Project.Api.Infrastructure.Data.Seeding
{
    public class UserBookSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserBook>().HasData(new UserBook { Id = Guid.Parse("00000000-0000-0000-0000-000000000001"), BookId = Guid.Parse("00000000-0000-0000-0000-000000000001"), UserId = Guid.Parse("00000000-0000-0000-0000-000000000002") });
            modelBuilder.Entity<UserBook>().HasData(new UserBook { Id = Guid.Parse("00000000-0000-0000-0000-000000000002"), BookId = Guid.Parse("00000000-0000-0000-0000-000000000002"), UserId = Guid.Parse("00000000-0000-0000-0000-000000000002") });
            modelBuilder.Entity<UserBook>().HasData(new UserBook { Id = Guid.Parse("00000000-0000-0000-0000-000000000003"), BookId = Guid.Parse("00000000-0000-0000-0000-000000000002"), UserId = Guid.Parse("00000000-0000-0000-0000-000000000001") });
            modelBuilder.Entity<UserBook>().HasData(new UserBook { Id = Guid.Parse("00000000-0000-0000-0000-000000000004"), BookId = Guid.Parse("00000000-0000-0000-0000-000000000003"), UserId = Guid.Parse("00000000-0000-0000-0000-000000000003") });
            modelBuilder.Entity<UserBook>().HasData(new UserBook { Id = Guid.Parse("00000000-0000-0000-0000-000000000005"), BookId = Guid.Parse("00000000-0000-0000-0000-000000000004"), UserId = Guid.Parse("00000000-0000-0000-0000-000000000004") });
            modelBuilder.Entity<UserBook>().HasData(new UserBook { Id = Guid.Parse("00000000-0000-0000-0000-000000000006"), BookId = Guid.Parse("00000000-0000-0000-0000-000000000005"), UserId = Guid.Parse("00000000-0000-0000-0000-000000000005") });
            modelBuilder.Entity<UserBook>().HasData(new UserBook { Id = Guid.Parse("00000000-0000-0000-0000-000000000007"), BookId = Guid.Parse("00000000-0000-0000-0000-000000000006"), UserId = Guid.Parse("00000000-0000-0000-0000-000000000006") });
            modelBuilder.Entity<UserBook>().HasData(new UserBook { Id = Guid.Parse("00000000-0000-0000-0000-000000000008"), BookId = Guid.Parse("00000000-0000-0000-0000-000000000007"), UserId = Guid.Parse("00000000-0000-0000-0000-000000000007") });
            modelBuilder.Entity<UserBook>().HasData(new UserBook { Id = Guid.Parse("00000000-0000-0000-0000-000000000009"), BookId = Guid.Parse("00000000-0000-0000-0000-000000000008"), UserId = Guid.Parse("00000000-0000-0000-0000-000000000008") });
            modelBuilder.Entity<UserBook>().HasData(new UserBook { Id = Guid.Parse("00000000-0000-0000-0000-000000000010"), BookId = Guid.Parse("00000000-0000-0000-0000-000000000009"), UserId = Guid.Parse("00000000-0000-0000-0000-000000000009") });
            modelBuilder.Entity<UserBook>().HasData(new UserBook { Id = Guid.Parse("00000000-0000-0000-0000-000000000011"), BookId = Guid.Parse("00000000-0000-0000-0000-000000000010"), UserId = Guid.Parse("00000000-0000-0000-0000-000000000010") });
            modelBuilder.Entity<UserBook>().HasData(new UserBook { Id = Guid.Parse("00000000-0000-0000-0000-000000000012"), BookId = Guid.Parse("00000000-0000-0000-0000-000000000011"), UserId = Guid.Parse("00000000-0000-0000-0000-000000000011") });
            modelBuilder.Entity<UserBook>().HasData(new UserBook { Id = Guid.Parse("00000000-0000-0000-0000-000000000013"), BookId = Guid.Parse("00000000-0000-0000-0000-000000000012"), UserId = Guid.Parse("00000000-0000-0000-0000-000000000012") });
        }
    }
}
