using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymMangementDAL.Migrations
{
    /// <inheritdoc />
    public partial class ReFixOwnedEntityFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Weight",
                table: "Members",
                newName: "HealthRecord_Weight");

            migrationBuilder.RenameColumn(
                name: "Note",
                table: "Members",
                newName: "HealthRecord_Note");

            migrationBuilder.RenameColumn(
                name: "Height",
                table: "Members",
                newName: "HealthRecord_Height");

            migrationBuilder.RenameColumn(
                name: "BloodType",
                table: "Members",
                newName: "HealthRecord_BloodType");

            migrationBuilder.AddColumn<DateTime>(
                name: "HealthRecord_UpdatedAt",
                table: "Members",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HealthRecord_UpdatedAt",
                table: "Members");

            migrationBuilder.RenameColumn(
                name: "HealthRecord_Weight",
                table: "Members",
                newName: "Weight");

            migrationBuilder.RenameColumn(
                name: "HealthRecord_Note",
                table: "Members",
                newName: "Note");

            migrationBuilder.RenameColumn(
                name: "HealthRecord_Height",
                table: "Members",
                newName: "Height");

            migrationBuilder.RenameColumn(
                name: "HealthRecord_BloodType",
                table: "Members",
                newName: "BloodType");
        }
    }
}
