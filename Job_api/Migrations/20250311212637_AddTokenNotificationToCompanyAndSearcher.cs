using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Job_api.Migrations
{
    /// <inheritdoc />
    public partial class AddTokenNotificationToCompanyAndSearcher : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TokenNotification",
                table: "Searchers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TokenNotification",
                table: "companies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TokenNotification",
                table: "Searchers");

            migrationBuilder.DropColumn(
                name: "TokenNotification",
                table: "companies");
        }
    }
}
