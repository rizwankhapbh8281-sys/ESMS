using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ESMS.Migrations
{
    /// <inheritdoc />
    public partial class SubmenuRepeatTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "created_by",
                table: "SubMenuMasters",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "created_date",
                table: "SubMenuMasters",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "modified_by",
                table: "SubMenuMasters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "modified_date",
                table: "SubMenuMasters",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "created_by",
                table: "SubMenuMasters");

            migrationBuilder.DropColumn(
                name: "created_date",
                table: "SubMenuMasters");

            migrationBuilder.DropColumn(
                name: "modified_by",
                table: "SubMenuMasters");

            migrationBuilder.DropColumn(
                name: "modified_date",
                table: "SubMenuMasters");
        }
    }
}
