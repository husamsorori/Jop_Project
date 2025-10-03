using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Job_api.Migrations
{
    /// <inheritdoc />
    public partial class ss : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Experiences_Searchers_SearcherId",
                table: "Experiences");

            migrationBuilder.DropForeignKey(
                name: "FK_interest_Searchers_SearcherId",
                table: "interest");

            migrationBuilder.DropForeignKey(
                name: "FK_Searchers_Users_UserId",
                table: "Searchers");

            migrationBuilder.DropForeignKey(
                name: "FK_Skils_Searchers_SearcherId",
                table: "Skils");

            migrationBuilder.DropIndex(
                name: "IX_Skils_SearcherId",
                table: "Skils");

            migrationBuilder.DropIndex(
                name: "IX_interest_SearcherId",
                table: "interest");

            migrationBuilder.DropIndex(
                name: "IX_Experiences_SearcherId",
                table: "Experiences");

            migrationBuilder.DropColumn(
                name: "SearcherId",
                table: "Skils");

            migrationBuilder.DropColumn(
                name: "SearcherId",
                table: "interest");

            migrationBuilder.DropColumn(
                name: "SearcherId",
                table: "Experiences");

            migrationBuilder.RenameColumn(
                name: "Type_work",
                table: "Searchers",
                newName: "age");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "Searchers",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Type_work_hours",
                table: "Searchers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Img",
                table: "Searchers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Cv",
                table: "Searchers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Searchers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ExperienceId",
                table: "Searchers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Gendr",
                table: "Searchers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Pass",
                table: "Searchers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "SkilId",
                table: "Searchers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Sta",
                table: "Searchers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "interestId",
                table: "Searchers",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Type_of_place",
                table: "Job_advertisements",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Time_work",
                table: "Job_advertisements",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Special",
                table: "Job_advertisements",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Period_work",
                table: "Job_advertisements",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "companies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Pass",
                table: "companies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Phone2",
                table: "companies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Expier_us",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SearcherId = table.Column<int>(type: "int", nullable: false),
                    ExperienceId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expier_us", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Expier_us_Experiences_ExperienceId",
                        column: x => x.ExperienceId,
                        principalTable: "Experiences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Expier_us_Searchers_SearcherId",
                        column: x => x.SearcherId,
                        principalTable: "Searchers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Interst_us",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SearcherId = table.Column<int>(type: "int", nullable: false),
                    interestId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Interst_us", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Interst_us_Searchers_SearcherId",
                        column: x => x.SearcherId,
                        principalTable: "Searchers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Interst_us_interest_interestId",
                        column: x => x.interestId,
                        principalTable: "interest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Skai_us",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SearcherId = table.Column<int>(type: "int", nullable: false),
                    SkilId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skai_us", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Skai_us_Searchers_SearcherId",
                        column: x => x.SearcherId,
                        principalTable: "Searchers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Skai_us_Skils_SkilId",
                        column: x => x.SkilId,
                        principalTable: "Skils",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Searchers_ExperienceId",
                table: "Searchers",
                column: "ExperienceId");

            migrationBuilder.CreateIndex(
                name: "IX_Searchers_interestId",
                table: "Searchers",
                column: "interestId");

            migrationBuilder.CreateIndex(
                name: "IX_Searchers_SkilId",
                table: "Searchers",
                column: "SkilId");

            migrationBuilder.CreateIndex(
                name: "IX_Expier_us_ExperienceId",
                table: "Expier_us",
                column: "ExperienceId");

            migrationBuilder.CreateIndex(
                name: "IX_Expier_us_SearcherId",
                table: "Expier_us",
                column: "SearcherId");

            migrationBuilder.CreateIndex(
                name: "IX_Interst_us_interestId",
                table: "Interst_us",
                column: "interestId");

            migrationBuilder.CreateIndex(
                name: "IX_Interst_us_SearcherId",
                table: "Interst_us",
                column: "SearcherId");

            migrationBuilder.CreateIndex(
                name: "IX_Skai_us_SearcherId",
                table: "Skai_us",
                column: "SearcherId");

            migrationBuilder.CreateIndex(
                name: "IX_Skai_us_SkilId",
                table: "Skai_us",
                column: "SkilId");

            migrationBuilder.AddForeignKey(
                name: "FK_Searchers_Experiences_ExperienceId",
                table: "Searchers",
                column: "ExperienceId",
                principalTable: "Experiences",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Searchers_Skils_SkilId",
                table: "Searchers",
                column: "SkilId",
                principalTable: "Skils",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Searchers_Users_UserId",
                table: "Searchers",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Searchers_interest_interestId",
                table: "Searchers",
                column: "interestId",
                principalTable: "interest",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Searchers_Experiences_ExperienceId",
                table: "Searchers");

            migrationBuilder.DropForeignKey(
                name: "FK_Searchers_Skils_SkilId",
                table: "Searchers");

            migrationBuilder.DropForeignKey(
                name: "FK_Searchers_Users_UserId",
                table: "Searchers");

            migrationBuilder.DropForeignKey(
                name: "FK_Searchers_interest_interestId",
                table: "Searchers");

            migrationBuilder.DropTable(
                name: "Expier_us");

            migrationBuilder.DropTable(
                name: "Interst_us");

            migrationBuilder.DropTable(
                name: "Skai_us");

            migrationBuilder.DropIndex(
                name: "IX_Searchers_ExperienceId",
                table: "Searchers");

            migrationBuilder.DropIndex(
                name: "IX_Searchers_interestId",
                table: "Searchers");

            migrationBuilder.DropIndex(
                name: "IX_Searchers_SkilId",
                table: "Searchers");

            migrationBuilder.DropColumn(
                name: "Cv",
                table: "Searchers");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Searchers");

            migrationBuilder.DropColumn(
                name: "ExperienceId",
                table: "Searchers");

            migrationBuilder.DropColumn(
                name: "Gendr",
                table: "Searchers");

            migrationBuilder.DropColumn(
                name: "Pass",
                table: "Searchers");

            migrationBuilder.DropColumn(
                name: "SkilId",
                table: "Searchers");

            migrationBuilder.DropColumn(
                name: "Sta",
                table: "Searchers");

            migrationBuilder.DropColumn(
                name: "interestId",
                table: "Searchers");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "companies");

            migrationBuilder.DropColumn(
                name: "Pass",
                table: "companies");

            migrationBuilder.DropColumn(
                name: "Phone2",
                table: "companies");

            migrationBuilder.RenameColumn(
                name: "age",
                table: "Searchers",
                newName: "Type_work");

            migrationBuilder.AddColumn<int>(
                name: "SearcherId",
                table: "Skils",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "Searchers",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Type_work_hours",
                table: "Searchers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Img",
                table: "Searchers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Type_of_place",
                table: "Job_advertisements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Time_work",
                table: "Job_advertisements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Special",
                table: "Job_advertisements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Period_work",
                table: "Job_advertisements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SearcherId",
                table: "interest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SearcherId",
                table: "Experiences",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Skils_SearcherId",
                table: "Skils",
                column: "SearcherId");

            migrationBuilder.CreateIndex(
                name: "IX_interest_SearcherId",
                table: "interest",
                column: "SearcherId");

            migrationBuilder.CreateIndex(
                name: "IX_Experiences_SearcherId",
                table: "Experiences",
                column: "SearcherId");

            migrationBuilder.AddForeignKey(
                name: "FK_Experiences_Searchers_SearcherId",
                table: "Experiences",
                column: "SearcherId",
                principalTable: "Searchers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_interest_Searchers_SearcherId",
                table: "interest",
                column: "SearcherId",
                principalTable: "Searchers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Searchers_Users_UserId",
                table: "Searchers",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Skils_Searchers_SearcherId",
                table: "Skils",
                column: "SearcherId",
                principalTable: "Searchers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
