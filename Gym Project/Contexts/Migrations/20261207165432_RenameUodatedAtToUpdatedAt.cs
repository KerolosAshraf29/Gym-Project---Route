using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gym_Project.Contexts.Migrations
{
    /// <inheritdoc />
    public partial class RenameUodatedAtToUpdatedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UodatedAt",
                table: "Trainers",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "UodatedAt",
                table: "Sessions",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "UodatedAt",
                table: "plans",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "UodatedAt",
                table: "Memberships",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "UodatedAt",
                table: "Members",
                newName: "UpdatedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Trainers",
                newName: "UodatedAt");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Sessions",
                newName: "UodatedAt");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "plans",
                newName: "UodatedAt");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Memberships",
                newName: "UodatedAt");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Members",
                newName: "UodatedAt");
        }
    }
}
