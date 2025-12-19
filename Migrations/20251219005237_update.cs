using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyFirstApp.Migrations
{
    /// <inheritdoc />
    public partial class update : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "movies",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "movies",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "movies",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "movies",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "movies",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "movies",
                keyColumn: "Id",
                keyValue: 9);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "movies",
                columns: new[] { "Id", "DateAjoutMovie", "GenreId", "ImageFile", "Name", "Stock" },
                values: new object[,]
                {
                    { 4, new DateTime(2025, 8, 1, 13, 20, 0, 0, DateTimeKind.Unspecified), 7, "inception.jpg", "Inception", 9 },
                    { 5, new DateTime(2025, 9, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), 7, "matrix.jpg", "The Matrix", 15 },
                    { 6, new DateTime(2025, 10, 5, 18, 30, 0, 0, DateTimeKind.Unspecified), 3, "joker.jpg", "Joker", 8 },
                    { 7, new DateTime(2025, 11, 12, 14, 0, 0, 0, DateTimeKind.Unspecified), 10, "coco.jpg", "Coco", 11 },
                    { 8, new DateTime(2025, 12, 1, 16, 45, 0, 0, DateTimeKind.Unspecified), 1, "endgame.jpg", "Avengers: Endgame", 20 },
                    { 9, new DateTime(2025, 12, 15, 19, 0, 0, 0, DateTimeKind.Unspecified), 5, "lalaland.jpg", "La La Land", 6 }
                });
        }
    }
}
