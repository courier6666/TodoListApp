using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoListApp.WebApi.Migrations
{
    /// <inheritdoc />
    public partial class TodoTaskTagAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);

            _ = migrationBuilder.CreateTable(
                name: "TodoTaskTagEntity",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TagName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                },
                constraints: table =>
                {
                    _ = table.PrimaryKey("PK_TodoTaskTagEntity", x => x.Id);
                });

            _ = migrationBuilder.CreateTable(
                name: "TodoTaskEntityTodoTaskTagEntity",
                columns: table => new
                {
                    TagsId = table.Column<long>(type: "bigint", nullable: false),
                    TasksId = table.Column<long>(type: "bigint", nullable: false),
                },
                constraints: table =>
                {
                    _ = table.PrimaryKey("PK_TodoTaskEntityTodoTaskTagEntity", x => new { x.TagsId, x.TasksId });
                    _ = table.ForeignKey(
                        name: "FK_TodoTaskEntityTodoTaskTagEntity_TodoTaskTagEntity_TagsId",
                        column: x => x.TagsId,
                        principalTable: "TodoTaskTagEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    _ = table.ForeignKey(
                        name: "FK_TodoTaskEntityTodoTaskTagEntity_TodoTasks_TasksId",
                        column: x => x.TasksId,
                        principalTable: "TodoTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            _ = migrationBuilder.CreateIndex(
                name: "IX_TodoTaskEntityTodoTaskTagEntity_TasksId",
                table: "TodoTaskEntityTodoTaskTagEntity",
                column: "TasksId");

            _ = migrationBuilder.CreateIndex(
                name: "IX_TodoTaskTagEntity_TagName",
                table: "TodoTaskTagEntity",
                column: "TagName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);

            _ = migrationBuilder.DropTable(
                name: "TodoTaskEntityTodoTaskTagEntity");

            _ = migrationBuilder.DropTable(
                name: "TodoTaskTagEntity");
        }
    }
}
