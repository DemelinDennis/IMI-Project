using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Imi.Project.Api.Infrastructure.Migrations
{
    public partial class DeleteUnwantedUserLoginName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LoginName",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "UserName" },
                values: new object[] { "f68cf315-ae2a-4c18-abe5-9855bfce05f5", "AQAAAAEAACcQAAAAENYuh54NoKCrhxQREDV4R2fmWmC237L766cKb8s02Dmlkst9shK+/Fd9aQLGmBPzAw==", "Dennis" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000002"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "UserName" },
                values: new object[] { "3da8189e-e991-4f9c-a985-6430bfcc59c1", "AQAAAAEAACcQAAAAECPygUxUYQB2mOomTvWdXO3/g/zZr0SQD2eYLW9z+tiAWtqEZm+GUqgWbSb3gaKZDQ==", "Ariane" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000003"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "UserName" },
                values: new object[] { "75ddaaaa-40ad-4e0c-adc0-b371d019e80c", "AQAAAAEAACcQAAAAED/6n9QWdA2rGnaDZkfgkIcID7Am7qFimQ/3PoA9lWktvWpTSCv58/QK04qjftpjIw==", "Carroll" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000004"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "UserName" },
                values: new object[] { "315f8a91-c375-4e43-bcbf-e6076c5dec10", "AQAAAAEAACcQAAAAEG7p2ytLTSOxsftwL9Ji0WEsi+cPJ3qZQi0djEsHx41I5q08WiVYr3e5e7IkEqYv3w==", "Lawson" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000005"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "UserName" },
                values: new object[] { "52ead19a-d882-4177-87c4-1b04dcaf5d4b", "AQAAAAEAACcQAAAAEKa+DsLmoV3IDT27IAenlJAQhxbcXdBhzVQNTLAMOf+YgWJA4rFwUxgj5c8eQMhYJA==", "Lowry" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000006"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "UserName" },
                values: new object[] { "4d5b8b2a-ee2f-4292-95ba-190301ce5762", "AQAAAAEAACcQAAAAEG3fqa9F1xVCjmy++YVlVlklcrRv8g/pptCakgKoBCJPpfKdHCXO3LM6cXnw6G684w==", "Prosser" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000007"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "UserName" },
                values: new object[] { "fc431b26-e080-4aad-aab1-710942f407ae", "AQAAAAEAACcQAAAAEGvcFaF4+PTBSE4MW83D+Hqm1JfavMTuf1VAOYVVXpKxBttBWzusE4i2JYpxW5zikA==", "Worthington" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000008"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "UserName" },
                values: new object[] { "b3b60a98-d180-4c9f-99ab-455a83893a13", "AQAAAAEAACcQAAAAEBoqoYwjw4V5EmhhtxMkKg+uNPDDbKqbmQjMaYJz0qL07ZJJzq5EtcOeuuqYcxKyAA==", "Ferry" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000009"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "UserName" },
                values: new object[] { "26239078-e89a-4695-96ad-d1c12bd7c855", "AQAAAAEAACcQAAAAEEN5oWaFBZ1J/mhFDQK/1+m+36blKfndb3sx9Wna0LXtuuT3EW9spGxAqTOhwRCciA==", "Suarez" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000010"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "UserName" },
                values: new object[] { "0a65a9ee-5c44-4168-99a0-2127c9100ff1", "AQAAAAEAACcQAAAAED8opBldFbSqSkauZDCOCP5R/e3x77B9DqKGWlx9oS8fc8yiQfSLbITUnVW6RbwcYw==", "Mcleod" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000011"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "UserName" },
                values: new object[] { "5b3cd2cd-16c6-4392-a417-ffc8d5c1483c", "AQAAAAEAACcQAAAAEJmRrNmx7FM24TDEd4Qvhc1YDJbgIhPywVIbo0W6sPtOJiRfpri8nCfHK+6XevJZwg==", "Healy" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000012"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "UserName" },
                values: new object[] { "6b256854-839f-4c84-aae3-e13021434959", "AQAAAAEAACcQAAAAEG5Jr/LEEQWX9QFgI08+1uD9eNmZ2V9OszSqO6Mfyn3YiPiD3GGswkwRrwcF7EKbdA==", "Power" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000013"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "UserName" },
                values: new object[] { "3ea4bf04-caf2-4a0e-9dcf-d6dd282c723c", "AQAAAAEAACcQAAAAEP6DWfORE/mGSP1QLxfTzS+KWHb4DKBzg2a/jw4XXoilWILFFB9A/pNWU6D8vb60fg==", "Medina" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000014"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "UserName" },
                values: new object[] { "146ce3d1-8dba-4d9b-8b9b-3509aad02aea", "AQAAAAEAACcQAAAAELRZx3+Gd/1XI/8B3BD+4NjvSz2/8O1EzWRkTGr2hHNTQybwJ68UJj9Lsb6It9M/3w==", "Boone" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LoginName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                columns: new[] { "ConcurrencyStamp", "LoginName", "PasswordHash", "UserName" },
                values: new object[] { "fb914e78-ef05-4618-af43-5ecb3cf3a305", "Dennis", "AQAAAAEAACcQAAAAELiHzd6IFt9eBp/qPQptiUEK1IgD5cQa6aX++jbQAtxpPG8bIo4AFVA1Tu/7b2f4zQ==", null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000002"),
                columns: new[] { "ConcurrencyStamp", "LoginName", "PasswordHash", "UserName" },
                values: new object[] { "f7459ca6-ded1-44ab-85b1-2be69725bdda", "Ariane", "AQAAAAEAACcQAAAAEFC+yD0Ct8emMMkyXUH0AlxBG6W4sXK6apYSc8KNpW2WtIQvLu5Be48vO2cFMkqedA==", null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000003"),
                columns: new[] { "ConcurrencyStamp", "LoginName", "PasswordHash", "UserName" },
                values: new object[] { "1159fab0-1652-4b4d-8e80-169d9950add0", "Carroll", "AQAAAAEAACcQAAAAEIfE2zQrduTRtsCFCRF0ZKv5xRit5nkRkr5R/sjSiCyA3HT0WIh2TpAxd9S3BK4zPw==", null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000004"),
                columns: new[] { "ConcurrencyStamp", "LoginName", "PasswordHash", "UserName" },
                values: new object[] { "75e95ed9-6e72-401a-b64f-ddfa441d1dd2", "Lawson", "AQAAAAEAACcQAAAAENrsk1HVvyL8qa8zfXakPyX1bfgB6oPAPImJuH2dDz5eNiLvQygVXOK63qJxKEMZUA==", null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000005"),
                columns: new[] { "ConcurrencyStamp", "LoginName", "PasswordHash", "UserName" },
                values: new object[] { "14173b59-d7e9-4334-8742-ab97ac69e299", "Lowry", "AQAAAAEAACcQAAAAELaeptrqHrk0lXOqvDaI023kit0xRMs0gGS+PjbGRKR4H6V1EqmKELwgNlyF3VkvvA==", null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000006"),
                columns: new[] { "ConcurrencyStamp", "LoginName", "PasswordHash", "UserName" },
                values: new object[] { "3e5ee2ff-9f7f-4d2d-a36b-1c893c883554", "Prosser", "AQAAAAEAACcQAAAAEOy0naRRdq8ZyQ7M8Q4a00qnXQeFXeEDlPo/mOiR1JHrrsTN8HwY+FMLtrfn8HXyYQ==", null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000007"),
                columns: new[] { "ConcurrencyStamp", "LoginName", "PasswordHash", "UserName" },
                values: new object[] { "94fd9e41-88b5-4c88-a3da-52071022084f", "Worthington", "AQAAAAEAACcQAAAAEHMqSOD0IDwA+FoET40Wq47n4lxIItrK5UPN7IWMkk6cim0ypO0jVu5NhPosuSMVgg==", null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000008"),
                columns: new[] { "ConcurrencyStamp", "LoginName", "PasswordHash", "UserName" },
                values: new object[] { "014ded58-6c6d-4c19-ab5a-84a31e97ce6d", "Ferry", "AQAAAAEAACcQAAAAEOMswv5jl6VJ11mYBryE0Zyx7WxJQIAz2/FAqh88dzRyCeYopC8yNp+OppdDEzNSgA==", null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000009"),
                columns: new[] { "ConcurrencyStamp", "LoginName", "PasswordHash", "UserName" },
                values: new object[] { "9fd73a82-f012-4f91-9e67-c01c62531050", "Suarez", "AQAAAAEAACcQAAAAEMMjC9Tx4Tv+4J0Ifkjx90R8k21RYXS46gSCivobRO24HFH736wzUl70WUrmiuKvkQ==", null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000010"),
                columns: new[] { "ConcurrencyStamp", "LoginName", "PasswordHash", "UserName" },
                values: new object[] { "41f950cc-205a-47a0-843b-0dcf4301791a", "Mcleod", "AQAAAAEAACcQAAAAEGvtGq3MiAYeObLJ3kWQXdPh1Nv6qzPFVZq0LV/+2stsxobNKGmfteyAJiWPqV/vWw==", null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000011"),
                columns: new[] { "ConcurrencyStamp", "LoginName", "PasswordHash", "UserName" },
                values: new object[] { "4a80067e-2cb3-4445-b30b-626964d2bf74", "Healy", "AQAAAAEAACcQAAAAEIFP77WxQ6ZZP6+SN50TMbgnfzEM12loGif3csV8LgHOLXjc7F5R0g1/jqJ8uIIo5A==", null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000012"),
                columns: new[] { "ConcurrencyStamp", "LoginName", "PasswordHash", "UserName" },
                values: new object[] { "d09ff729-5cdb-4340-895c-1dfd83db789e", "Power", "AQAAAAEAACcQAAAAEK7Xnvi0rD48ZAEgAUa7IhFyhVFkLbM86M9+swaRvO4B3sIcr9UZs1rkydWuMfQqDg==", null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000013"),
                columns: new[] { "ConcurrencyStamp", "LoginName", "PasswordHash", "UserName" },
                values: new object[] { "f4b5b30b-3aae-47a6-bd72-885844791127", "Medina", "AQAAAAEAACcQAAAAEEe5ZlvrU028WNvVI9aVSdgawnEe8p6SWIKMISCq9+tXtzMPtrN1EQ7JfbOzQEKg+w==", null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000014"),
                columns: new[] { "ConcurrencyStamp", "LoginName", "PasswordHash", "UserName" },
                values: new object[] { "ee8c1347-240d-4877-a3af-a764cd34235f", "Boone", "AQAAAAEAACcQAAAAED+XOs8G5iXuxiQpp7oSBdoOPe/eunNSSCjwvMXLAP8cdua8LmMQFxzImj7cXP+oSA==", null });
        }
    }
}
