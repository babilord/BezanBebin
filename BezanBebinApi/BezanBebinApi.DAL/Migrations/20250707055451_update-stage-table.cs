using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BezanBebinApi.DAL.Migrations
{
    /// <inheritdoc />
    public partial class updatestagetable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "Stages",
                newName: "ContentType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ContentType",
                table: "Stages",
                newName: "ImageUrl");
        }
    }
}
