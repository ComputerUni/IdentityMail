using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IdentityMailProject.Migrations
{
    /// <inheritdoc />
    public partial class add_isdraft : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDraft",
                table: "UserMessages",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDraft",
                table: "UserMessages");
        }
    }
}
