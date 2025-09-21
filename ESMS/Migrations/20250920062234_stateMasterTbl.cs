using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ESMS.Migrations
{
    /// <inheritdoc />
    public partial class stateMasterTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "stateMasters",
                columns: table => new
                {
                    state_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    state_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    country_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_stateMasters", x => x.state_id);
                    table.ForeignKey(
                        name: "FK_stateMasters_countryMasters_country_id",
                        column: x => x.country_id,
                        principalTable: "countryMasters",
                        principalColumn: "country_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_stateMasters_country_id",
                table: "stateMasters",
                column: "country_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "stateMasters");
        }
    }
}
