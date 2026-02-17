using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Purrse.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddParsedDataToImportBatch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ParsedDataJson",
                table: "import_batches",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ParsedDataJson",
                table: "import_batches");
        }
    }
}
