using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyFirstApp.Migrations
{
    /// <inheritdoc />
    public partial class addemoredata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "movies",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "movies",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.UpdateData(
                table: "movies",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateAjoutMovie", "GenreId", "ImageFile", "Name", "Stock" },
                values: new object[] { new DateTime(2025, 7, 20, 15, 45, 0, 0, DateTimeKind.Unspecified), 10, "spiritedaway.jpg", "Spirited Away", 5 });

            migrationBuilder.UpdateData(
                table: "movies",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateAjoutMovie", "GenreId", "ImageFile", "Name", "Stock" },
                values: new object[] { new DateTime(2025, 8, 1, 13, 20, 0, 0, DateTimeKind.Unspecified), 7, "inception.jpg", "Inception", 9 });

            migrationBuilder.InsertData(
                table: "movies",
                columns: new[] { "Id", "DateAjoutMovie", "GenreId", "ImageFile", "Name", "Stock" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 5, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 7, "interstellar.jpg", "Interstellar", 12 },
                    { 2, new DateTime(2025, 6, 15, 11, 30, 0, 0, DateTimeKind.Unspecified), 3, "parasite.jpg", "Parasite", 7 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "movies",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "movies",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.UpdateData(
                table: "movies",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateAjoutMovie", "GenreId", "ImageFile", "Name", "Stock" },
                values: new object[] { new DateTime(2024, 1, 15, 10, 30, 0, 0, DateTimeKind.Unspecified), 1, null, "The Shawshank Redemption", 10 });

            migrationBuilder.UpdateData(
                table: "movies",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateAjoutMovie", "GenreId", "ImageFile", "Name", "Stock" },
                values: new object[] { new DateTime(2024, 2, 20, 14, 45, 0, 0, DateTimeKind.Unspecified), 1, null, "The Godfather", 5 });

            migrationBuilder.InsertData(
                table: "movies",
                columns: new[] { "Id", "DateAjoutMovie", "GenreId", "ImageFile", "Name", "Stock" },
                values: new object[,]
                {
                    { 5, new DateTime(2024, 3, 10, 16, 20, 0, 0, DateTimeKind.Unspecified), 1, null, "Mad Max: Fury Road", 8 },
                    { 6, new DateTime(2024, 4, 5, 12, 15, 0, 0, DateTimeKind.Unspecified), 1, null, "Die Hard", 0 }
                });
        }
    }
}
