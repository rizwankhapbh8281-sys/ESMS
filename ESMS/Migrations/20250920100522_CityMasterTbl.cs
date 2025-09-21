using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ESMS.Migrations
{
    /// <inheritdoc />
    public partial class CityMasterTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
        }
    }
}
