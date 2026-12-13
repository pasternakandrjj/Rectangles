using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rectangles.Migrations
{
    /// <inheritdoc />
    public partial class BoundingBoxIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Rectangles_Height",
                table: "Rectangles");

            migrationBuilder.DropIndex(
                name: "IX_Rectangles_Width",
                table: "Rectangles");

            migrationBuilder.CreateIndex(
                name: "IX_Rectangles_X_Y",
                table: "Rectangles",
                columns: new[] { "X", "Y" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Rectangles_X_Y",
                table: "Rectangles");

            migrationBuilder.CreateIndex(
                name: "IX_Rectangles_Height",
                table: "Rectangles",
                column: "Height");

            migrationBuilder.CreateIndex(
                name: "IX_Rectangles_Width",
                table: "Rectangles",
                column: "Width");
        }
    }
}
