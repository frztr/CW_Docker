using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repositories.Migrations
{
    /// <inheritdoc />
    public partial class AlignModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "src",
                table: "vehicle_photo",
                newName: "file");

            migrationBuilder.RenameIndex(
                name: "IX_vehicle_photo_src",
                table: "vehicle_photo",
                newName: "IX_vehicle_photo_file");

            migrationBuilder.RenameColumn(
                name: "src",
                table: "vehicle_document",
                newName: "file");

            migrationBuilder.RenameIndex(
                name: "IX_vehicle_document_src",
                table: "vehicle_document",
                newName: "IX_vehicle_document_file");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "file",
                table: "vehicle_photo",
                newName: "src");

            migrationBuilder.RenameIndex(
                name: "IX_vehicle_photo_file",
                table: "vehicle_photo",
                newName: "IX_vehicle_photo_src");

            migrationBuilder.RenameColumn(
                name: "file",
                table: "vehicle_document",
                newName: "src");

            migrationBuilder.RenameIndex(
                name: "IX_vehicle_document_file",
                table: "vehicle_document",
                newName: "IX_vehicle_document_src");
        }
    }
}
