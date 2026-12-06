using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BezanBebinApi.DAL.Migrations
{
    /// <inheritdoc />
    public partial class addstageidtogameprofilestagetable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GameList_AspNetUsers_CreatedBy",
                table: "GameList");

            migrationBuilder.DropForeignKey(
                name: "FK_GameProfile_AspNetUsers_CreatedBy",
                table: "GameProfile");

            migrationBuilder.DropForeignKey(
                name: "FK_GameProfile_GameList_GameListId",
                table: "GameProfile");

            migrationBuilder.DropForeignKey(
                name: "FK_GameProfileStage_AspNetUsers_CreatedBy",
                table: "GameProfileStage");

            migrationBuilder.DropForeignKey(
                name: "FK_GameProfileStage_GameProfile_GameProfileId",
                table: "GameProfileStage");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GameProfileStage",
                table: "GameProfileStage");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GameProfile",
                table: "GameProfile");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GameList",
                table: "GameList");

            migrationBuilder.RenameTable(
                name: "GameProfileStage",
                newName: "GameProfileStages");

            migrationBuilder.RenameTable(
                name: "GameProfile",
                newName: "GameProfiles");

            migrationBuilder.RenameTable(
                name: "GameList",
                newName: "GameLists");

            migrationBuilder.RenameIndex(
                name: "IX_GameProfileStage_GameProfileId",
                table: "GameProfileStages",
                newName: "IX_GameProfileStages_GameProfileId");

            migrationBuilder.RenameIndex(
                name: "IX_GameProfileStage_CreatedBy",
                table: "GameProfileStages",
                newName: "IX_GameProfileStages_CreatedBy");

            migrationBuilder.RenameIndex(
                name: "IX_GameProfile_GameListId",
                table: "GameProfiles",
                newName: "IX_GameProfiles_GameListId");

            migrationBuilder.RenameIndex(
                name: "IX_GameProfile_CreatedBy",
                table: "GameProfiles",
                newName: "IX_GameProfiles_CreatedBy");

            migrationBuilder.RenameIndex(
                name: "IX_GameList_CreatedBy",
                table: "GameLists",
                newName: "IX_GameLists_CreatedBy");

            migrationBuilder.AddColumn<long>(
                name: "StageId",
                table: "GameProfileStages",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddPrimaryKey(
                name: "PK_GameProfileStages",
                table: "GameProfileStages",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GameProfiles",
                table: "GameProfiles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GameLists",
                table: "GameLists",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_GameProfileStages_StageId",
                table: "GameProfileStages",
                column: "StageId");

            migrationBuilder.AddForeignKey(
                name: "FK_GameLists_AspNetUsers_CreatedBy",
                table: "GameLists",
                column: "CreatedBy",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GameProfiles_AspNetUsers_CreatedBy",
                table: "GameProfiles",
                column: "CreatedBy",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GameProfiles_GameLists_GameListId",
                table: "GameProfiles",
                column: "GameListId",
                principalTable: "GameLists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GameProfileStages_AspNetUsers_CreatedBy",
                table: "GameProfileStages",
                column: "CreatedBy",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GameProfileStages_GameProfiles_GameProfileId",
                table: "GameProfileStages",
                column: "GameProfileId",
                principalTable: "GameProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GameProfileStages_Stages_StageId",
                table: "GameProfileStages",
                column: "StageId",
                principalTable: "Stages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GameLists_AspNetUsers_CreatedBy",
                table: "GameLists");

            migrationBuilder.DropForeignKey(
                name: "FK_GameProfiles_AspNetUsers_CreatedBy",
                table: "GameProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_GameProfiles_GameLists_GameListId",
                table: "GameProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_GameProfileStages_AspNetUsers_CreatedBy",
                table: "GameProfileStages");

            migrationBuilder.DropForeignKey(
                name: "FK_GameProfileStages_GameProfiles_GameProfileId",
                table: "GameProfileStages");

            migrationBuilder.DropForeignKey(
                name: "FK_GameProfileStages_Stages_StageId",
                table: "GameProfileStages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GameProfileStages",
                table: "GameProfileStages");

            migrationBuilder.DropIndex(
                name: "IX_GameProfileStages_StageId",
                table: "GameProfileStages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GameProfiles",
                table: "GameProfiles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GameLists",
                table: "GameLists");

            migrationBuilder.DropColumn(
                name: "StageId",
                table: "GameProfileStages");

            migrationBuilder.RenameTable(
                name: "GameProfileStages",
                newName: "GameProfileStage");

            migrationBuilder.RenameTable(
                name: "GameProfiles",
                newName: "GameProfile");

            migrationBuilder.RenameTable(
                name: "GameLists",
                newName: "GameList");

            migrationBuilder.RenameIndex(
                name: "IX_GameProfileStages_GameProfileId",
                table: "GameProfileStage",
                newName: "IX_GameProfileStage_GameProfileId");

            migrationBuilder.RenameIndex(
                name: "IX_GameProfileStages_CreatedBy",
                table: "GameProfileStage",
                newName: "IX_GameProfileStage_CreatedBy");

            migrationBuilder.RenameIndex(
                name: "IX_GameProfiles_GameListId",
                table: "GameProfile",
                newName: "IX_GameProfile_GameListId");

            migrationBuilder.RenameIndex(
                name: "IX_GameProfiles_CreatedBy",
                table: "GameProfile",
                newName: "IX_GameProfile_CreatedBy");

            migrationBuilder.RenameIndex(
                name: "IX_GameLists_CreatedBy",
                table: "GameList",
                newName: "IX_GameList_CreatedBy");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GameProfileStage",
                table: "GameProfileStage",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GameProfile",
                table: "GameProfile",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GameList",
                table: "GameList",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GameList_AspNetUsers_CreatedBy",
                table: "GameList",
                column: "CreatedBy",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GameProfile_AspNetUsers_CreatedBy",
                table: "GameProfile",
                column: "CreatedBy",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GameProfile_GameList_GameListId",
                table: "GameProfile",
                column: "GameListId",
                principalTable: "GameList",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GameProfileStage_AspNetUsers_CreatedBy",
                table: "GameProfileStage",
                column: "CreatedBy",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GameProfileStage_GameProfile_GameProfileId",
                table: "GameProfileStage",
                column: "GameProfileId",
                principalTable: "GameProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
