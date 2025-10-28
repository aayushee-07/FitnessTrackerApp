using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _fitnesstrackerApp441.Migrations
{
    /// <inheritdoc />
    public partial class AddCaloriesToActivity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Calories",
                table: "Activities",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Calories",
                table: "Activities");
        }
    }
}
