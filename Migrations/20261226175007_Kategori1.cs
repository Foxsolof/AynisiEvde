using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AynısıEvde.Migrations
{
    /// <inheritdoc />
    public partial class Kategori1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "kategoriler",
                columns: new[] { "category_id", "category_name" },
                values: new object[,]
                {
                    { 1, "Glutensiz" },
                    { 2, "Kahvaltı" },
                    { 3, "Ogle" },
                    { 4, "Aksam" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "kategoriler",
                keyColumn: "category_id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "kategoriler",
                keyColumn: "category_id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "kategoriler",
                keyColumn: "category_id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "kategoriler",
                keyColumn: "category_id",
                keyValue: 4);
        }
    }
}
