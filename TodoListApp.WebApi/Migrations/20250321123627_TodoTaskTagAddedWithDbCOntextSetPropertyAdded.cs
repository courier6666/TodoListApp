using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoListApp.WebApi.Migrations
{
    /// <inheritdoc />
    public partial class TodoTaskTagAddedWithDbCOntextSetPropertyAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TodoTaskEntityTodoTaskTagEntity_TodoTaskTagEntity_TagsId",
                table: "TodoTaskEntityTodoTaskTagEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TodoTaskTagEntity",
                table: "TodoTaskTagEntity");

            migrationBuilder.RenameTable(
                name: "TodoTaskTagEntity",
                newName: "TodoTaskTags");

            migrationBuilder.RenameIndex(
                name: "IX_TodoTaskTagEntity_TagName",
                table: "TodoTaskTags",
                newName: "IX_TodoTaskTags_TagName");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TodoTaskTags",
                table: "TodoTaskTags",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TodoTaskEntityTodoTaskTagEntity_TodoTaskTags_TagsId",
                table: "TodoTaskEntityTodoTaskTagEntity",
                column: "TagsId",
                principalTable: "TodoTaskTags",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TodoTaskEntityTodoTaskTagEntity_TodoTaskTags_TagsId",
                table: "TodoTaskEntityTodoTaskTagEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TodoTaskTags",
                table: "TodoTaskTags");

            migrationBuilder.RenameTable(
                name: "TodoTaskTags",
                newName: "TodoTaskTagEntity");

            migrationBuilder.RenameIndex(
                name: "IX_TodoTaskTags_TagName",
                table: "TodoTaskTagEntity",
                newName: "IX_TodoTaskTagEntity_TagName");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TodoTaskTagEntity",
                table: "TodoTaskTagEntity",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TodoTaskEntityTodoTaskTagEntity_TodoTaskTagEntity_TagsId",
                table: "TodoTaskEntityTodoTaskTagEntity",
                column: "TagsId",
                principalTable: "TodoTaskTagEntity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
