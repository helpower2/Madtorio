using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Madtorio.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddIpAddressToModRequestsAndVotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add IpAddress column to ModRequestLogs
            migrationBuilder.AddColumn<string>(
                name: "IpAddress",
                table: "ModRequestLogs",
                type: "TEXT",
                maxLength: 45,
                nullable: false,
                defaultValue: "");

            // Make Username nullable in ModRequestLogs
            migrationBuilder.AlterColumn<string>(
                name: "Username",
                table: "ModRequestLogs",
                type: "TEXT",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100);

            // Add IpAddress column to ModRequestVotes
            migrationBuilder.AddColumn<string>(
                name: "IpAddress",
                table: "ModRequestVotes",
                type: "TEXT",
                maxLength: 45,
                nullable: false,
                defaultValue: "");

            // Make Username nullable in ModRequestVotes
            migrationBuilder.AlterColumn<string>(
                name: "Username",
                table: "ModRequestVotes",
                type: "TEXT",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100);

            // Drop old unique index on (ModRequestId, Username)
            migrationBuilder.DropIndex(
                name: "IX_ModRequestVotes_ModRequestId_Username",
                table: "ModRequestVotes");

            // Create new unique index on (ModRequestId, IpAddress)
            migrationBuilder.CreateIndex(
                name: "IX_ModRequestVotes_ModRequestId_IpAddress",
                table: "ModRequestVotes",
                columns: new[] { "ModRequestId", "IpAddress" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop new unique index
            migrationBuilder.DropIndex(
                name: "IX_ModRequestVotes_ModRequestId_IpAddress",
                table: "ModRequestVotes");

            // Restore old unique index on (ModRequestId, Username)
            migrationBuilder.CreateIndex(
                name: "IX_ModRequestVotes_ModRequestId_Username",
                table: "ModRequestVotes",
                columns: new[] { "ModRequestId", "Username" },
                unique: true);

            // Make Username required again in ModRequestVotes
            migrationBuilder.AlterColumn<string>(
                name: "Username",
                table: "ModRequestVotes",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100,
                oldNullable: true);

            // Remove IpAddress from ModRequestVotes
            migrationBuilder.DropColumn(
                name: "IpAddress",
                table: "ModRequestVotes");

            // Make Username required again in ModRequestLogs
            migrationBuilder.AlterColumn<string>(
                name: "Username",
                table: "ModRequestLogs",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100,
                oldNullable: true);

            // Remove IpAddress from ModRequestLogs
            migrationBuilder.DropColumn(
                name: "IpAddress",
                table: "ModRequestLogs");
        }
    }
}
