using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Imi.Project.Api.Infrastructure.Migrations
{
    public partial class FixErrorUserSeeding : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    UserName = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(maxLength: 256, nullable: true),
                    Email = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(nullable: false),
                    PasswordHash = table.Column<string>(nullable: true),
                    SecurityStamp = table.Column<string>(nullable: true),
                    ConcurrencyStamp = table.Column<string>(nullable: true),
                    PhoneNumber = table.Column<string>(nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(nullable: false),
                    TwoFactorEnabled = table.Column<bool>(nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(nullable: true),
                    LockoutEnabled = table.Column<bool>(nullable: false),
                    AccessFailedCount = table.Column<int>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    FirstName = table.Column<string>(nullable: true),
                    LoginName = table.Column<string>(nullable: true),
                    UserType = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    FirstName = table.Column<string>(nullable: true),
                    Nationality = table.Column<string>(nullable: true),
                    Sex = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CategoryName = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<Guid>(nullable: false),
                    ClaimType = table.Column<string>(nullable: true),
                    ClaimValue = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(nullable: false),
                    ClaimType = table.Column<string>(nullable: true),
                    ClaimValue = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(nullable: true),
                    UserId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(nullable: false),
                    RoleId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<Guid>(nullable: false),
                    LoginProvider = table.Column<string>(maxLength: 128, nullable: false),
                    Name = table.Column<string>(maxLength: 128, nullable: false),
                    Value = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Titel = table.Column<string>(nullable: true),
                    ReleaseDate = table.Column<DateTime>(nullable: false),
                    AmountPages = table.Column<int>(nullable: false),
                    AuthorId = table.Column<Guid>(nullable: false),
                    CategoryId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Books_Authors_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Authors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Books_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserBook",
                columns: table => new
                {
                    BookId = table.Column<Guid>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    Id = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserBook", x => new { x.BookId, x.UserId });
                    table.ForeignKey(
                        name: "FK_UserBook_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserBook_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LockoutEnabled", "LockoutEnd", "LoginName", "Name", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName", "UserType" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000014"), 0, "ee8c1347-240d-4877-a3af-a764cd34235f", null, false, "Nicholas", false, null, "Boone", "Boone", null, null, "AQAAAAEAACcQAAAAED+XOs8G5iXuxiQpp7oSBdoOPe/eunNSSCjwvMXLAP8cdua8LmMQFxzImj7cXP+oSA==", null, false, null, false, null, "User" },
                    { new Guid("00000000-0000-0000-0000-000000000012"), 0, "d09ff729-5cdb-4340-895c-1dfd83db789e", null, false, "Vinnie", false, null, "Power", "Power", null, null, "AQAAAAEAACcQAAAAEK7Xnvi0rD48ZAEgAUa7IhFyhVFkLbM86M9+swaRvO4B3sIcr9UZs1rkydWuMfQqDg==", null, false, null, false, null, "User" },
                    { new Guid("00000000-0000-0000-0000-000000000011"), 0, "4a80067e-2cb3-4445-b30b-626964d2bf74", null, false, "Niko", false, null, "Healy", "Healy", null, null, "AQAAAAEAACcQAAAAEIFP77WxQ6ZZP6+SN50TMbgnfzEM12loGif3csV8LgHOLXjc7F5R0g1/jqJ8uIIo5A==", null, false, null, false, null, "User" },
                    { new Guid("00000000-0000-0000-0000-000000000010"), 0, "41f950cc-205a-47a0-843b-0dcf4301791a", null, false, "Haley", false, null, "Mcleod", "Mcleod", null, null, "AQAAAAEAACcQAAAAEGvtGq3MiAYeObLJ3kWQXdPh1Nv6qzPFVZq0LV/+2stsxobNKGmfteyAJiWPqV/vWw==", null, false, null, false, null, "User" },
                    { new Guid("00000000-0000-0000-0000-000000000009"), 0, "9fd73a82-f012-4f91-9e67-c01c62531050", null, false, "Maiya", false, null, "Suarez", "Suarez", null, null, "AQAAAAEAACcQAAAAEMMjC9Tx4Tv+4J0Ifkjx90R8k21RYXS46gSCivobRO24HFH736wzUl70WUrmiuKvkQ==", null, false, null, false, null, "User" },
                    { new Guid("00000000-0000-0000-0000-000000000008"), 0, "014ded58-6c6d-4c19-ab5a-84a31e97ce6d", null, false, "Finlay", false, null, "Ferry", "Ferry", null, null, "AQAAAAEAACcQAAAAEOMswv5jl6VJ11mYBryE0Zyx7WxJQIAz2/FAqh88dzRyCeYopC8yNp+OppdDEzNSgA==", null, false, null, false, null, "User" },
                    { new Guid("00000000-0000-0000-0000-000000000007"), 0, "94fd9e41-88b5-4c88-a3da-52071022084f", null, false, "Evan", false, null, "Worthington", "Worthington", null, null, "AQAAAAEAACcQAAAAEHMqSOD0IDwA+FoET40Wq47n4lxIItrK5UPN7IWMkk6cim0ypO0jVu5NhPosuSMVgg==", null, false, null, false, null, "User" },
                    { new Guid("00000000-0000-0000-0000-000000000006"), 0, "3e5ee2ff-9f7f-4d2d-a36b-1c893c883554", null, false, "Kylan", false, null, "Prosser", "Prosser", null, null, "AQAAAAEAACcQAAAAEOy0naRRdq8ZyQ7M8Q4a00qnXQeFXeEDlPo/mOiR1JHrrsTN8HwY+FMLtrfn8HXyYQ==", null, false, null, false, null, "User" },
                    { new Guid("00000000-0000-0000-0000-000000000005"), 0, "14173b59-d7e9-4334-8742-ab97ac69e299", null, false, "Ed", false, null, "Lowry", "Lowry", null, null, "AQAAAAEAACcQAAAAELaeptrqHrk0lXOqvDaI023kit0xRMs0gGS+PjbGRKR4H6V1EqmKELwgNlyF3VkvvA==", null, false, null, false, null, "User" },
                    { new Guid("00000000-0000-0000-0000-000000000004"), 0, "75e95ed9-6e72-401a-b64f-ddfa441d1dd2", null, false, "Nala", false, null, "Lawson", "Lawson", null, null, "AQAAAAEAACcQAAAAENrsk1HVvyL8qa8zfXakPyX1bfgB6oPAPImJuH2dDz5eNiLvQygVXOK63qJxKEMZUA==", null, false, null, false, null, "User" },
                    { new Guid("00000000-0000-0000-0000-000000000003"), 0, "1159fab0-1652-4b4d-8e80-169d9950add0", null, false, "Voilet", false, null, "Carroll", "Carroll", null, null, "AQAAAAEAACcQAAAAEIfE2zQrduTRtsCFCRF0ZKv5xRit5nkRkr5R/sjSiCyA3HT0WIh2TpAxd9S3BK4zPw==", null, false, null, false, null, "User" },
                    { new Guid("00000000-0000-0000-0000-000000000002"), 0, "f7459ca6-ded1-44ab-85b1-2be69725bdda", null, false, "Ariane", false, null, "Ariane", "Doe", null, null, "AQAAAAEAACcQAAAAEFC+yD0Ct8emMMkyXUH0AlxBG6W4sXK6apYSc8KNpW2WtIQvLu5Be48vO2cFMkqedA==", null, false, null, false, null, "User" },
                    { new Guid("00000000-0000-0000-0000-000000000001"), 0, "fb914e78-ef05-4618-af43-5ecb3cf3a305", null, false, "Dennis", false, null, "Dennis", "Doe", null, null, "AQAAAAEAACcQAAAAELiHzd6IFt9eBp/qPQptiUEK1IgD5cQa6aX++jbQAtxpPG8bIo4AFVA1Tu/7b2f4zQ==", null, false, null, false, null, "Admin" },
                    { new Guid("00000000-0000-0000-0000-000000000013"), 0, "f4b5b30b-3aae-47a6-bd72-885844791127", null, false, "Medina", false, null, "Medina", "Humairaa", null, null, "AQAAAAEAACcQAAAAEEe5ZlvrU028WNvVI9aVSdgawnEe8p6SWIKMISCq9+tXtzMPtrN1EQ7JfbOzQEKg+w==", null, false, null, false, null, "User" }
                });

            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "Id", "FirstName", "Name", "Nationality", "Sex" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), "John", "Doe", "BE", "Male" },
                    { new Guid("00000000-0000-0000-0000-000000000012"), "Akhtar", "Hattie", "BE", "Female" },
                    { new Guid("00000000-0000-0000-0000-000000000002"), "Jane", "Doe", "BE", "Female" },
                    { new Guid("00000000-0000-0000-0000-000000000003"), "Philips", "Herbie", "BE", "Male" },
                    { new Guid("00000000-0000-0000-0000-000000000004"), "Brooks", "Sian", "BE", "Female" },
                    { new Guid("00000000-0000-0000-0000-000000000014"), "Winters", "Gaia", "BE", "Female" },
                    { new Guid("00000000-0000-0000-0000-000000000005"), "Bullock", "Ronaldo", "BE", "Male" },
                    { new Guid("00000000-0000-0000-0000-000000000006"), "Burke", "Tatiana", "BE", "Female" },
                    { new Guid("00000000-0000-0000-0000-000000000007"), "Crossley", "Aiden", "BE", "Male" },
                    { new Guid("00000000-0000-0000-0000-000000000008"), "Ballard", "Mujtaba", "BE", "Female" },
                    { new Guid("00000000-0000-0000-0000-000000000009"), "Callahan", "Macey", "BE", "Male" },
                    { new Guid("00000000-0000-0000-0000-000000000010"), "Millington", "Ritchie", "BE", "Male" },
                    { new Guid("00000000-0000-0000-0000-000000000013"), "Vinson", "Oskar", "BE", "Male" },
                    { new Guid("00000000-0000-0000-0000-000000000015"), "John", "Devan", "BE", "Male" },
                    { new Guid("00000000-0000-0000-0000-000000000011"), "Hook", "Monique", "BE", "Female" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CategoryName" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), "Fantasy" },
                    { new Guid("00000000-0000-0000-0000-000000000010"), "Romance" },
                    { new Guid("00000000-0000-0000-0000-000000000009"), "Comedy" },
                    { new Guid("00000000-0000-0000-0000-000000000008"), "Action" },
                    { new Guid("00000000-0000-0000-0000-000000000007"), "Manga" },
                    { new Guid("00000000-0000-0000-0000-000000000006"), "Drama" },
                    { new Guid("00000000-0000-0000-0000-000000000004"), "Non-fictie" },
                    { new Guid("00000000-0000-0000-0000-000000000003"), "Fictie" },
                    { new Guid("00000000-0000-0000-0000-000000000002"), "Educational" },
                    { new Guid("00000000-0000-0000-0000-000000000011"), "History" },
                    { new Guid("00000000-0000-0000-0000-000000000005"), "Adventure" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "AmountPages", "AuthorId", "CategoryId", "ReleaseDate", "Titel" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), 200, new Guid("00000000-0000-0000-0000-000000000002"), new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2010, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Grijze Jager" },
                    { new Guid("00000000-0000-0000-0000-000000000002"), 120, new Guid("00000000-0000-0000-0000-000000000001"), new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2018, 5, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Javascript For Beginners" },
                    { new Guid("00000000-0000-0000-0000-000000000003"), 140, new Guid("00000000-0000-0000-0000-000000000003"), new Guid("00000000-0000-0000-0000-000000000003"), new DateTime(2014, 3, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aliens" },
                    { new Guid("00000000-0000-0000-0000-000000000004"), 173, new Guid("00000000-0000-0000-0000-000000000004"), new Guid("00000000-0000-0000-0000-000000000004"), new DateTime(2014, 4, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Africa" },
                    { new Guid("00000000-0000-0000-0000-000000000005"), 90, new Guid("00000000-0000-0000-0000-000000000005"), new Guid("00000000-0000-0000-0000-000000000005"), new DateTime(2014, 4, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "The great adventure" },
                    { new Guid("00000000-0000-0000-0000-000000000006"), 134, new Guid("00000000-0000-0000-0000-000000000006"), new Guid("00000000-0000-0000-0000-000000000006"), new DateTime(2015, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Romeo and Julia" },
                    { new Guid("00000000-0000-0000-0000-000000000007"), 205, new Guid("00000000-0000-0000-0000-000000000007"), new Guid("00000000-0000-0000-0000-000000000007"), new DateTime(2016, 6, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "I will eat your pancreas" },
                    { new Guid("00000000-0000-0000-0000-000000000008"), 138, new Guid("00000000-0000-0000-0000-000000000008"), new Guid("00000000-0000-0000-0000-000000000008"), new DateTime(2017, 7, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "James Bond" },
                    { new Guid("00000000-0000-0000-0000-000000000009"), 50, new Guid("00000000-0000-0000-0000-000000000009"), new Guid("00000000-0000-0000-0000-000000000009"), new DateTime(2018, 8, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mr.Bean" },
                    { new Guid("00000000-0000-0000-0000-000000000010"), 350, new Guid("00000000-0000-0000-0000-000000000010"), new Guid("00000000-0000-0000-0000-000000000010"), new DateTime(2019, 9, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "The Kiss" },
                    { new Guid("00000000-0000-0000-0000-000000000011"), 410, new Guid("00000000-0000-0000-0000-000000000011"), new Guid("00000000-0000-0000-0000-000000000011"), new DateTime(2009, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "World War 2" },
                    { new Guid("00000000-0000-0000-0000-000000000012"), 400, new Guid("00000000-0000-0000-0000-000000000012"), new Guid("00000000-0000-0000-0000-000000000011"), new DateTime(2005, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "World War 1" }
                });

            migrationBuilder.InsertData(
                table: "UserBook",
                columns: new[] { "BookId", "UserId", "Id" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), new Guid("00000000-0000-0000-0000-000000000002"), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("00000000-0000-0000-0000-000000000002"), new Guid("00000000-0000-0000-0000-000000000002"), new Guid("00000000-0000-0000-0000-000000000002") },
                    { new Guid("00000000-0000-0000-0000-000000000002"), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("00000000-0000-0000-0000-000000000003") },
                    { new Guid("00000000-0000-0000-0000-000000000003"), new Guid("00000000-0000-0000-0000-000000000003"), new Guid("00000000-0000-0000-0000-000000000004") },
                    { new Guid("00000000-0000-0000-0000-000000000004"), new Guid("00000000-0000-0000-0000-000000000004"), new Guid("00000000-0000-0000-0000-000000000005") },
                    { new Guid("00000000-0000-0000-0000-000000000005"), new Guid("00000000-0000-0000-0000-000000000005"), new Guid("00000000-0000-0000-0000-000000000006") },
                    { new Guid("00000000-0000-0000-0000-000000000006"), new Guid("00000000-0000-0000-0000-000000000006"), new Guid("00000000-0000-0000-0000-000000000007") },
                    { new Guid("00000000-0000-0000-0000-000000000007"), new Guid("00000000-0000-0000-0000-000000000007"), new Guid("00000000-0000-0000-0000-000000000008") },
                    { new Guid("00000000-0000-0000-0000-000000000008"), new Guid("00000000-0000-0000-0000-000000000008"), new Guid("00000000-0000-0000-0000-000000000009") },
                    { new Guid("00000000-0000-0000-0000-000000000009"), new Guid("00000000-0000-0000-0000-000000000009"), new Guid("00000000-0000-0000-0000-000000000010") },
                    { new Guid("00000000-0000-0000-0000-000000000010"), new Guid("00000000-0000-0000-0000-000000000010"), new Guid("00000000-0000-0000-0000-000000000011") },
                    { new Guid("00000000-0000-0000-0000-000000000011"), new Guid("00000000-0000-0000-0000-000000000011"), new Guid("00000000-0000-0000-0000-000000000012") },
                    { new Guid("00000000-0000-0000-0000-000000000012"), new Guid("00000000-0000-0000-0000-000000000012"), new Guid("00000000-0000-0000-0000-000000000013") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Books_AuthorId",
                table: "Books",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_CategoryId",
                table: "Books",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_UserBook_UserId",
                table: "UserBook",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "UserBook");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Authors");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
