using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BezanBebinApi.DAL.Migrations
{
    /// <inheritdoc />
    public partial class updategameprofilestage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LastStage",
                table: "GameProfileStages",
                newName: "NextStage");

            migrationBuilder.AddColumn<string>(
                name: "UserAnswer",
                table: "GameProfileStages",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserAnswer",
                table: "GameProfileStages");

            migrationBuilder.RenameColumn(
                name: "NextStage",
                table: "GameProfileStages",
                newName: "LastStage");
        }
    }
}
