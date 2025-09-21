using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ESMS.Migrations
{
    /// <inheritdoc />
    public partial class SubMenuTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SubMenuMasters",
                columns: table => new
                {
                    SubMuenu_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubMuenu_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Menu_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubMenuMasters", x => x.SubMuenu_id);
                    table.ForeignKey(
                        name: "FK_SubMenuMasters_MenuMasters_Menu_id",
                        column: x => x.Menu_id,
                        principalTable: "MenuMasters",
                        principalColumn: "Menu_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SubMenuMasters_Menu_id",
                table: "SubMenuMasters",
                column: "Menu_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SubMenuMasters");
        }
    }
}
