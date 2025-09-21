using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ESMS.Migrations
{
    /// <inheritdoc />
    public partial class ReCityTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_RoleMaster",
                table: "RoleMaster");

            migrationBuilder.RenameTable(
                name: "RoleMaster",
                newName: "roleMasters");

            migrationBuilder.AddPrimaryKey(
                name: "PK_roleMasters",
                table: "roleMasters",
                column: "role_id");

            migrationBuilder.CreateTable(
                name: "cityMasters",
                columns: table => new
                {
                    city_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    city_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    state_id = table.Column<int>(type: "int", nullable: false),
                    created_by = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    modified_by = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    modified_date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cityMasters", x => x.city_id);
                    table.ForeignKey(
                        name: "FK_cityMasters_stateMasters_state_id",
                        column: x => x.state_id,
                        principalTable: "stateMasters",
                        principalColumn: "state_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_cityMasters_state_id",
                table: "cityMasters",
                column: "state_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cityMasters");

            migrationBuilder.DropPrimaryKey(
                name: "PK_roleMasters",
                table: "roleMasters");

            migrationBuilder.RenameTable(
                name: "roleMasters",
                newName: "RoleMaster");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RoleMaster",
                table: "RoleMaster",
                column: "role_id");
        }
    }
}
