using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BezanBebinApi.DAL.Migrations
{
    /// <inheritdoc />
    public partial class fix_country_stage_table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ShowOnCreateStore",
                table: "Countries",
                newName: "Show");

            migrationBuilder.RenameColumn(
                name: "ShowOnHomepage",
                table: "Categories",
                newName: "Show");

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                table: "Stages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Difficulty",
                table: "Stages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Stages_CountryId",
                table: "Stages",
                column: "CountryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Stages_Countries_CountryId",
                table: "Stages",
                column: "CountryId",
                principalTable: "Countries",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stages_Countries_CountryId",
                table: "Stages");

            migrationBuilder.DropIndex(
                name: "IX_Stages_CountryId",
                table: "Stages");

            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "Stages");

            migrationBuilder.DropColumn(
                name: "Difficulty",
                table: "Stages");

            migrationBuilder.RenameColumn(
                name: "Show",
                table: "Countries",
                newName: "ShowOnCreateStore");

            migrationBuilder.RenameColumn(
                name: "Show",
                table: "Categories",
                newName: "ShowOnHomepage");
        }
    }
}
