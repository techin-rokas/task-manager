using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskManager.Migrations
{
    /// <inheritdoc />
    public partial class AddUserLastTaskId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LastTaskId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_LastTaskId",
                table: "Users",
                column: "LastTaskId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Tasks_LastTaskId",
                table: "Users",
                column: "LastTaskId",
                principalTable: "Tasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Tasks_LastTaskId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_LastTaskId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "LastTaskId",
                table: "Users");
        }
    }
}
