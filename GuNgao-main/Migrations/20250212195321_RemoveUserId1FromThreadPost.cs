using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GuNgao.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUserId1FromThreadPost : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comment_ThreadPost_ThreadPostId",
                table: "Comment");

            migrationBuilder.DropForeignKey(
                name: "FK_ThreadPost_Users_UserId",
                table: "ThreadPost");

            migrationBuilder.DropForeignKey(
                name: "FK_ThreadPost_Users_UserId1",
                table: "ThreadPost");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ThreadPost",
                table: "ThreadPost");

            migrationBuilder.DropIndex(
                name: "IX_ThreadPost_UserId",
                table: "ThreadPost");

            migrationBuilder.DropIndex(
                name: "IX_ThreadPost_UserId1",
                table: "ThreadPost");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "ThreadPost");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "ThreadPost");

            migrationBuilder.RenameTable(
                name: "ThreadPost",
                newName: "ThreadPosts");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ThreadPosts",
                table: "ThreadPosts",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Comment_ThreadPosts_ThreadPostId",
                table: "Comment",
                column: "ThreadPostId",
                principalTable: "ThreadPosts",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comment_ThreadPosts_ThreadPostId",
                table: "Comment");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ThreadPosts",
                table: "ThreadPosts");

            migrationBuilder.RenameTable(
                name: "ThreadPosts",
                newName: "ThreadPost");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "ThreadPost",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserId1",
                table: "ThreadPost",
                type: "integer",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ThreadPost",
                table: "ThreadPost",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ThreadPost_UserId",
                table: "ThreadPost",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ThreadPost_UserId1",
                table: "ThreadPost",
                column: "UserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Comment_ThreadPost_ThreadPostId",
                table: "Comment",
                column: "ThreadPostId",
                principalTable: "ThreadPost",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ThreadPost_Users_UserId",
                table: "ThreadPost",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ThreadPost_Users_UserId1",
                table: "ThreadPost",
                column: "UserId1",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
