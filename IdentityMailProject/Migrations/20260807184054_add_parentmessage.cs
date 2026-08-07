using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IdentityMailProject.Migrations
{
    /// <inheritdoc />
    public partial class add_parentmessage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ParentMessageId",
                table: "UserMessages",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserMessages_ParentMessageId",
                table: "UserMessages",
                column: "ParentMessageId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserMessages_UserMessages_ParentMessageId",
                table: "UserMessages",
                column: "ParentMessageId",
                principalTable: "UserMessages",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserMessages_UserMessages_ParentMessageId",
                table: "UserMessages");

            migrationBuilder.DropIndex(
                name: "IX_UserMessages_ParentMessageId",
                table: "UserMessages");

            migrationBuilder.DropColumn(
                name: "ParentMessageId",
                table: "UserMessages");
        }
    }
}
