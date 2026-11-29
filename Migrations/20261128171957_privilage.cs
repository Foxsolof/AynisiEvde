using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AynısıEvde.Migrations
{
    /// <inheritdoc />
    public partial class privilage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isadmin",
                table: "user_data_table");

            migrationBuilder.AddColumn<string>(
                name: "privilege_level",
                table: "user_data_table",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "user");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "privilege_level",
                table: "user_data_table");

            migrationBuilder.AddColumn<bool>(
                name: "isadmin",
                table: "user_data_table",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
