using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdapostAnimale.web.Migrations
{
    /// <inheritdoc />
    public partial class AddBreedEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Breed",
                table: "Animal");

            migrationBuilder.AddColumn<int>(
                name: "BreedID",
                table: "Animal",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Breed",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BreedName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Breed", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Animal_BreedID",
                table: "Animal",
                column: "BreedID");

            migrationBuilder.AddForeignKey(
                name: "FK_Animal_Breed_BreedID",
                table: "Animal",
                column: "BreedID",
                principalTable: "Breed",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Animal_Breed_BreedID",
                table: "Animal");

            migrationBuilder.DropTable(
                name: "Breed");

            migrationBuilder.DropIndex(
                name: "IX_Animal_BreedID",
                table: "Animal");

            migrationBuilder.DropColumn(
                name: "BreedID",
                table: "Animal");

            migrationBuilder.AddColumn<string>(
                name: "Breed",
                table: "Animal",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
