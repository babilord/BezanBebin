using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BezanBebinApi.DAL.Migrations
{
    /// <inheritdoc />
    public partial class add_Show_to_Stage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Show",
                table: "Stages",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Show",
                table: "Stages");
        }
    }
}
