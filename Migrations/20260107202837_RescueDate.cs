using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdapostAnimale.web.Migrations
{
    /// <inheritdoc />
    public partial class RescueDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "RescueDate",
                table: "Animal",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RescueDate",
                table: "Animal");
        }
    }
}
