using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NZWalk.Migrations
{
    /// <inheritdoc />
    public partial class updatedthenameofcolumnofImageDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Images",
                newName: "FileDescription");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FileDescription",
                table: "Images",
                newName: "Description");
        }
    }
}
