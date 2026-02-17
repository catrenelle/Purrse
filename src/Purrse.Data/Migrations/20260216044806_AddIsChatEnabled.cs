using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Purrse.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddIsChatEnabled : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsChatEnabled",
                table: "ai_categorization_settings",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsChatEnabled",
                table: "ai_categorization_settings");
        }
    }
}
