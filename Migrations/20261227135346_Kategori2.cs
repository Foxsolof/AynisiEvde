using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AynısıEvde.Migrations
{
    /// <inheritdoc />
    public partial class Kategori2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "kategoriler",
                columns: new[] { "category_id", "category_name" },
                values: new object[,]
                {
                    { 5, "Corba" },
                    { 6, "Tatlı" },
                    { 7, "Aperatif" }
                });

            migrationBuilder.InsertData(
                table: "recipe_category_list",
                columns: new[] { "category_id", "recipe_id" },
                values: new object[,]
                {
                    { 2, 1 },
                    { 3, 1 },
                    { 4, 1 },
                    { 2, 2 },
                    { 3, 2 },
                    { 4, 2 },
                    { 2, 3 },
                    { 3, 3 },
                    { 4, 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "kategoriler",
                keyColumn: "category_id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "kategoriler",
                keyColumn: "category_id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "kategoriler",
                keyColumn: "category_id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "recipe_category_list",
                keyColumns: new[] { "category_id", "recipe_id" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "recipe_category_list",
                keyColumns: new[] { "category_id", "recipe_id" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "recipe_category_list",
                keyColumns: new[] { "category_id", "recipe_id" },
                keyValues: new object[] { 4, 1 });

            migrationBuilder.DeleteData(
                table: "recipe_category_list",
                keyColumns: new[] { "category_id", "recipe_id" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "recipe_category_list",
                keyColumns: new[] { "category_id", "recipe_id" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "recipe_category_list",
                keyColumns: new[] { "category_id", "recipe_id" },
                keyValues: new object[] { 4, 2 });

            migrationBuilder.DeleteData(
                table: "recipe_category_list",
                keyColumns: new[] { "category_id", "recipe_id" },
                keyValues: new object[] { 2, 3 });

            migrationBuilder.DeleteData(
                table: "recipe_category_list",
                keyColumns: new[] { "category_id", "recipe_id" },
                keyValues: new object[] { 3, 3 });

            migrationBuilder.DeleteData(
                table: "recipe_category_list",
                keyColumns: new[] { "category_id", "recipe_id" },
                keyValues: new object[] { 4, 3 });
        }
    }
}
