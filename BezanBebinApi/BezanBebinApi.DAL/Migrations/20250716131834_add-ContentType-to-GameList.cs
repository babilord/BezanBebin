using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BezanBebinApi.DAL.Migrations
{
    /// <inheritdoc />
    public partial class addContentTypetoGameList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "GameList",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "GameList");
        }
    }
}
