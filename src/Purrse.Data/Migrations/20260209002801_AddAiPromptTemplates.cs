using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Purrse.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAiPromptTemplates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SystemPrompt",
                table: "ai_categorization_settings",
                type: "character varying(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserPromptTemplate",
                table: "ai_categorization_settings",
                type: "character varying(4000)",
                maxLength: 4000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SystemPrompt",
                table: "ai_categorization_settings");

            migrationBuilder.DropColumn(
                name: "UserPromptTemplate",
                table: "ai_categorization_settings");
        }
    }
}
