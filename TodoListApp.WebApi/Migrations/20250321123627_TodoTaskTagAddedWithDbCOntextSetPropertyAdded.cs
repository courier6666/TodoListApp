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
            ArgumentNullException.ThrowIfNull(migrationBuilder);

            _ = migrationBuilder.DropForeignKey(
                name: "FK_TodoTaskEntityTodoTaskTagEntity_TodoTaskTagEntity_TagsId",
                table: "TodoTaskEntityTodoTaskTagEntity");

            _ = migrationBuilder.DropPrimaryKey(
                name: "PK_TodoTaskTagEntity",
                table: "TodoTaskTagEntity");

            _ = migrationBuilder.RenameTable(
                name: "TodoTaskTagEntity",
                newName: "TodoTaskTags");

            _ = migrationBuilder.RenameIndex(
                name: "IX_TodoTaskTagEntity_TagName",
                table: "TodoTaskTags",
                newName: "IX_TodoTaskTags_TagName");

            _ = migrationBuilder.AddPrimaryKey(
                name: "PK_TodoTaskTags",
                table: "TodoTaskTags",
                column: "Id");

            _ = migrationBuilder.AddForeignKey(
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
            ArgumentNullException.ThrowIfNull(migrationBuilder);

            _ = migrationBuilder.DropForeignKey(
                name: "FK_TodoTaskEntityTodoTaskTagEntity_TodoTaskTags_TagsId",
                table: "TodoTaskEntityTodoTaskTagEntity");

            _ = migrationBuilder.DropPrimaryKey(
                name: "PK_TodoTaskTags",
                table: "TodoTaskTags");

            _ = migrationBuilder.RenameTable(
                name: "TodoTaskTags",
                newName: "TodoTaskTagEntity");

            _ = migrationBuilder.RenameIndex(
                name: "IX_TodoTaskTags_TagName",
                table: "TodoTaskTagEntity",
                newName: "IX_TodoTaskTagEntity_TagName");

            _ = migrationBuilder.AddPrimaryKey(
                name: "PK_TodoTaskTagEntity",
                table: "TodoTaskTagEntity",
                column: "Id");

            _ = migrationBuilder.AddForeignKey(
                name: "FK_TodoTaskEntityTodoTaskTagEntity_TodoTaskTagEntity_TagsId",
                table: "TodoTaskEntityTodoTaskTagEntity",
                column: "TagsId",
                principalTable: "TodoTaskTagEntity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
