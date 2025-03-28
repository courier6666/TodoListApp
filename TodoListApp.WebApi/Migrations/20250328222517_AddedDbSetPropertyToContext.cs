using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoListApp.WebApi.Migrations
{
    /// <inheritdoc />
    public partial class AddedDbSetPropertyToContext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TodoTaskCommentEntity_TodoTasks_TaskId",
                table: "TodoTaskCommentEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TodoTaskCommentEntity",
                table: "TodoTaskCommentEntity");

            migrationBuilder.RenameTable(
                name: "TodoTaskCommentEntity",
                newName: "TodoTaskComments");

            migrationBuilder.RenameIndex(
                name: "IX_TodoTaskCommentEntity_TaskId",
                table: "TodoTaskComments",
                newName: "IX_TodoTaskComments_TaskId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TodoTaskComments",
                table: "TodoTaskComments",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TodoTaskComments_TodoTasks_TaskId",
                table: "TodoTaskComments",
                column: "TaskId",
                principalTable: "TodoTasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TodoTaskComments_TodoTasks_TaskId",
                table: "TodoTaskComments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TodoTaskComments",
                table: "TodoTaskComments");

            migrationBuilder.RenameTable(
                name: "TodoTaskComments",
                newName: "TodoTaskCommentEntity");

            migrationBuilder.RenameIndex(
                name: "IX_TodoTaskComments_TaskId",
                table: "TodoTaskCommentEntity",
                newName: "IX_TodoTaskCommentEntity_TaskId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TodoTaskCommentEntity",
                table: "TodoTaskCommentEntity",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TodoTaskCommentEntity_TodoTasks_TaskId",
                table: "TodoTaskCommentEntity",
                column: "TaskId",
                principalTable: "TodoTasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
