using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Job_api.Migrations
{
    /// <inheritdoc />
    public partial class sds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "addres_Jobs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Desc = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_addres_Jobs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Country",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Country", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Desires",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Desires", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Searcher_Datas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type_work = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Special = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location_Work = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Searcher_Datas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    User_type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "companies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type_Company = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name_Company = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Section = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Desc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Special = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_companies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_companies_Country_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Country",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Searchers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Full_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type_work_hours = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type_work = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Special = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Education_level = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    B_Date = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Searchers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Searchers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Works_Files",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name_full = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Discrip = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Special = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Works_Files", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Works_Files_companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Experiences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name_comp = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type_Exper = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Start_Date = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    End_Date = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name_Exper = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Salry = table.Column<int>(type: "int", nullable: false),
                    SearcherId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Experiences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Experiences_Searchers_SearcherId",
                        column: x => x.SearcherId,
                        principalTable: "Searchers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "interest",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SearcherId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_interest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_interest_Searchers_SearcherId",
                        column: x => x.SearcherId,
                        principalTable: "Searchers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Skils",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SearcherId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skils", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Skils_Searchers_SearcherId",
                        column: x => x.SearcherId,
                        principalTable: "Searchers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Job_advertisements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name_job = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Permanence_type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type_of_place = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descrip = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Special = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Salry = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Period_Exper = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Period_work = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Time_work = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    Works_FileId = table.Column<int>(type: "int", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Job_advertisements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Job_advertisements_Country_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Country",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Job_advertisements_Works_Files_Works_FileId",
                        column: x => x.Works_FileId,
                        principalTable: "Works_Files",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Job_advertisements_companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Time = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date_of_receipt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SearcherId = table.Column<int>(type: "int", nullable: false),
                    Works_FileId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Messages_Searchers_SearcherId",
                        column: x => x.SearcherId,
                        principalTable: "Searchers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Messages_Works_Files_Works_FileId",
                        column: x => x.Works_FileId,
                        principalTable: "Works_Files",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Recept_data = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Present_data = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Number_Present = table.Column<int>(type: "int", nullable: false),
                    Statuse = table.Column<int>(type: "int", nullable: false),
                    Accept = table.Column<int>(type: "int", nullable: false),
                    Un_Accept = table.Column<int>(type: "int", nullable: false),
                    Time = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Job_advertisementId = table.Column<int>(type: "int", nullable: false),
                    SearcherId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Job_advertisements_Job_advertisementId",
                        column: x => x.Job_advertisementId,
                        principalTable: "Job_advertisements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Orders_Searchers_SearcherId",
                        column: x => x.SearcherId,
                        principalTable: "Searchers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_companies_CountryId",
                table: "companies",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Experiences_SearcherId",
                table: "Experiences",
                column: "SearcherId");

            migrationBuilder.CreateIndex(
                name: "IX_interest_SearcherId",
                table: "interest",
                column: "SearcherId");

            migrationBuilder.CreateIndex(
                name: "IX_Job_advertisements_CompanyId",
                table: "Job_advertisements",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Job_advertisements_CountryId",
                table: "Job_advertisements",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Job_advertisements_Works_FileId",
                table: "Job_advertisements",
                column: "Works_FileId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_SearcherId",
                table: "Messages",
                column: "SearcherId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_Works_FileId",
                table: "Messages",
                column: "Works_FileId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_Job_advertisementId",
                table: "Orders",
                column: "Job_advertisementId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_SearcherId",
                table: "Orders",
                column: "SearcherId");

            migrationBuilder.CreateIndex(
                name: "IX_Searchers_UserId",
                table: "Searchers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Skils_SearcherId",
                table: "Skils",
                column: "SearcherId");

            migrationBuilder.CreateIndex(
                name: "IX_Works_Files_CompanyId",
                table: "Works_Files",
                column: "CompanyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "addres_Jobs");

            migrationBuilder.DropTable(
                name: "Desires");

            migrationBuilder.DropTable(
                name: "Experiences");

            migrationBuilder.DropTable(
                name: "interest");

            migrationBuilder.DropTable(
                name: "Messages");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Searcher_Datas");

            migrationBuilder.DropTable(
                name: "Skils");

            migrationBuilder.DropTable(
                name: "Job_advertisements");

            migrationBuilder.DropTable(
                name: "Searchers");

            migrationBuilder.DropTable(
                name: "Works_Files");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "companies");

            migrationBuilder.DropTable(
                name: "Country");
        }
    }
}
