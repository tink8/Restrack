using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestrackDbContext.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FirstName = table.Column<string>(type: "TEXT", nullable: false),
                    LastName = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Orcid = table.Column<string>(type: "TEXT", nullable: true),
                    Affiliation = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Publications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    PublicationType = table.Column<string>(type: "TEXT", nullable: false),
                    IssnIsbn = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Publications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ResultReferences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Year = table.Column<int>(type: "INTEGER", nullable: true),
                    Doi = table.Column<string>(type: "TEXT", nullable: true),
                    Url = table.Column<string>(type: "TEXT", nullable: true),
                    Type = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResultReferences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ResultTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResultTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SearchKeywords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SearchKeywords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ScientificResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Year = table.Column<int>(type: "INTEGER", nullable: false),
                    Doi = table.Column<string>(type: "TEXT", nullable: true),
                    Summary = table.Column<string>(type: "TEXT", nullable: true),
                    ResultTypeId = table.Column<int>(type: "INTEGER", nullable: false),
                    PublicationId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScientificResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScientificResults_Publications_PublicationId",
                        column: x => x.PublicationId,
                        principalTable: "Publications",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ScientificResults_ResultTypes_ResultTypeId",
                        column: x => x.ResultTypeId,
                        principalTable: "ResultTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AuthorWorks",
                columns: table => new
                {
                    ScientificResultId = table.Column<int>(type: "INTEGER", nullable: false),
                    AuthorId = table.Column<int>(type: "INTEGER", nullable: false),
                    AuthorOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    Role = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuthorWorks", x => new { x.ScientificResultId, x.AuthorId });
                    table.ForeignKey(
                        name: "FK_AuthorWorks_Authors_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Authors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AuthorWorks_ScientificResults_ScientificResultId",
                        column: x => x.ScientificResultId,
                        principalTable: "ScientificResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ScientificResultKeywords",
                columns: table => new
                {
                    ScientificResultId = table.Column<int>(type: "INTEGER", nullable: false),
                    SearchKeywordId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScientificResultKeywords", x => new { x.ScientificResultId, x.SearchKeywordId });
                    table.ForeignKey(
                        name: "FK_ScientificResultKeywords_ScientificResults_ScientificResultId",
                        column: x => x.ScientificResultId,
                        principalTable: "ScientificResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ScientificResultKeywords_SearchKeywords_SearchKeywordId",
                        column: x => x.SearchKeywordId,
                        principalTable: "SearchKeywords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ScientificResultReferences",
                columns: table => new
                {
                    ScientificResultId = table.Column<int>(type: "INTEGER", nullable: false),
                    ResultReferenceId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScientificResultReferences", x => new { x.ScientificResultId, x.ResultReferenceId });
                    table.ForeignKey(
                        name: "FK_ScientificResultReferences_ResultReferences_ResultReferenceId",
                        column: x => x.ResultReferenceId,
                        principalTable: "ResultReferences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ScientificResultReferences_ScientificResults_ScientificResultId",
                        column: x => x.ScientificResultId,
                        principalTable: "ScientificResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Authors_Email",
                table: "Authors",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AuthorWorks_AuthorId",
                table: "AuthorWorks",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_ResultTypes_Name",
                table: "ResultTypes",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ScientificResultKeywords_SearchKeywordId",
                table: "ScientificResultKeywords",
                column: "SearchKeywordId");

            migrationBuilder.CreateIndex(
                name: "IX_ScientificResultReferences_ResultReferenceId",
                table: "ScientificResultReferences",
                column: "ResultReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_ScientificResults_PublicationId",
                table: "ScientificResults",
                column: "PublicationId");

            migrationBuilder.CreateIndex(
                name: "IX_ScientificResults_ResultTypeId",
                table: "ScientificResults",
                column: "ResultTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SearchKeywords_Name",
                table: "SearchKeywords",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuthorWorks");

            migrationBuilder.DropTable(
                name: "ScientificResultKeywords");

            migrationBuilder.DropTable(
                name: "ScientificResultReferences");

            migrationBuilder.DropTable(
                name: "Authors");

            migrationBuilder.DropTable(
                name: "SearchKeywords");

            migrationBuilder.DropTable(
                name: "ResultReferences");

            migrationBuilder.DropTable(
                name: "ScientificResults");

            migrationBuilder.DropTable(
                name: "Publications");

            migrationBuilder.DropTable(
                name: "ResultTypes");
        }
    }
}
