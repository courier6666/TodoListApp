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
            ArgumentNullException.ThrowIfNull(migrationBuilder);

            _ = migrationBuilder.DropForeignKey(
                name: "FK_TodoTaskCommentEntity_TodoTasks_TaskId",
                table: "TodoTaskCommentEntity");

            _ = migrationBuilder.DropPrimaryKey(
                name: "PK_TodoTaskCommentEntity",
                table: "TodoTaskCommentEntity");

            _ = migrationBuilder.RenameTable(
                name: "TodoTaskCommentEntity",
                newName: "TodoTaskComments");

            _ = migrationBuilder.RenameIndex(
                name: "IX_TodoTaskCommentEntity_TaskId",
                table: "TodoTaskComments",
                newName: "IX_TodoTaskComments_TaskId");

            _ = migrationBuilder.AddPrimaryKey(
                name: "PK_TodoTaskComments",
                table: "TodoTaskComments",
                column: "Id");

            _ = migrationBuilder.AddForeignKey(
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
            ArgumentNullException.ThrowIfNull(migrationBuilder);

            _ = migrationBuilder.DropForeignKey(
                name: "FK_TodoTaskComments_TodoTasks_TaskId",
                table: "TodoTaskComments");

            _ = migrationBuilder.DropPrimaryKey(
                name: "PK_TodoTaskComments",
                table: "TodoTaskComments");

            _ = migrationBuilder.RenameTable(
                name: "TodoTaskComments",
                newName: "TodoTaskCommentEntity");

            _ = migrationBuilder.RenameIndex(
                name: "IX_TodoTaskComments_TaskId",
                table: "TodoTaskCommentEntity",
                newName: "IX_TodoTaskCommentEntity_TaskId");

            _ = migrationBuilder.AddPrimaryKey(
                name: "PK_TodoTaskCommentEntity",
                table: "TodoTaskCommentEntity",
                column: "Id");

            _ = migrationBuilder.AddForeignKey(
                name: "FK_TodoTaskCommentEntity_TodoTasks_TaskId",
                table: "TodoTaskCommentEntity",
                column: "TaskId",
                principalTable: "TodoTasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
