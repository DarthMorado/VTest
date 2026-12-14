using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VTest.Db.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tags",
                columns: table => new
                {
                    NTG_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NTG_Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.NTG_Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    USR_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    USR_Username = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    USR_Token = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.USR_Id);
                });

            migrationBuilder.CreateTable(
                name: "Notes",
                columns: table => new
                {
                    NOT_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOT_Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NOT_Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NOT_USR_Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notes", x => x.NOT_Id);
                    table.ForeignKey(
                        name: "FK_Notes_Users_NOT_USR_Id",
                        column: x => x.NOT_USR_Id,
                        principalTable: "Users",
                        principalColumn: "USR_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NoteTags",
                columns: table => new
                {
                    CNT_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CNT_NOT_Id = table.Column<int>(type: "int", nullable: false),
                    CNT_NTG_Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NoteTags", x => x.CNT_Id);
                    table.ForeignKey(
                        name: "FK_NoteTags_Notes_CNT_NOT_Id",
                        column: x => x.CNT_NOT_Id,
                        principalTable: "Notes",
                        principalColumn: "NOT_Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NoteTags_Tags_CNT_NTG_Id",
                        column: x => x.CNT_NTG_Id,
                        principalTable: "Tags",
                        principalColumn: "NTG_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Notes_NOT_USR_Id",
                table: "Notes",
                column: "NOT_USR_Id");

            migrationBuilder.CreateIndex(
                name: "IX_NoteTags_CNT_NOT_Id_CNT_NTG_Id",
                table: "NoteTags",
                columns: new[] { "CNT_NOT_Id", "CNT_NTG_Id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NoteTags_CNT_NTG_Id",
                table: "NoteTags",
                column: "CNT_NTG_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NoteTags");

            migrationBuilder.DropTable(
                name: "Notes");

            migrationBuilder.DropTable(
                name: "Tags");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
