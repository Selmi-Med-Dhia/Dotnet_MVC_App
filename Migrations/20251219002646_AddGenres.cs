using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyFirstApp.Migrations
{
    /// <inheritdoc />
    public partial class AddGenres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "genres",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Action" },
                    { 2, "Comedy" },
                    { 3, "Drama" },
                    { 4, "Horror" },
                    { 5, "Romance" },
                    { 6, "Thriller" },
                    { 7, "Sci-Fi" },
                    { 8, "Fantasy" },
                    { 9, "Adventure" },
                    { 10, "Animation" }
                });

            migrationBuilder.InsertData(
                table: "movies",
                columns: new[] { "Id", "DateAjoutMovie", "GenreId", "ImageFile", "Name", "Stock" },
                values: new object[,]
                {
                    { 3, new DateTime(2024, 1, 15, 10, 30, 0, 0, DateTimeKind.Unspecified), 3, null, "The Shawshank Redemption", 10 },
                    { 4, new DateTime(2024, 2, 20, 14, 45, 0, 0, DateTimeKind.Unspecified), 1, null, "The Godfather", 5 },
                    { 5, new DateTime(2024, 3, 10, 16, 20, 0, 0, DateTimeKind.Unspecified), 1, null, "Mad Max: Fury Road", 8 },
                    { 6, new DateTime(2024, 4, 5, 12, 15, 0, 0, DateTimeKind.Unspecified), 1, null, "Die Hard", 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "movies",
                keyColumn: "Id",
                keyValue: 3);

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
                table: "genres",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "genres",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "genres",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "genres",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "genres",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "genres",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "genres",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "genres",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "genres",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "genres",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
