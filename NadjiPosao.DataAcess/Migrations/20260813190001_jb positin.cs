using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NadjiPosao.DataAcess.Migrations
{
    /// <inheritdoc />
    public partial class jbpositin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "SavedPositions");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "SavedPositions");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "SavedPositions");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "SavedPositions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "SavedPositions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "SavedPositions",
                type: "datetime2",
                nullable: true);
        }
    }
}
