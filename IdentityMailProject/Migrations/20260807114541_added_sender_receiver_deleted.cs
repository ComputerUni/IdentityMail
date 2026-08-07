using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IdentityMailProject.Migrations
{
    /// <inheritdoc />
    public partial class added_sender_receiver_deleted : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ReceiverDeleted",
                table: "UserMessages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SenderDeleted",
                table: "UserMessages",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReceiverDeleted",
                table: "UserMessages");

            migrationBuilder.DropColumn(
                name: "SenderDeleted",
                table: "UserMessages");
        }
    }
}
