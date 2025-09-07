using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace myAPP.Migrations
{
    /// <inheritdoc />
    public partial class Second : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_myApp",
                table: "myApp");

            migrationBuilder.RenameTable(
                name: "myApp",
                newName: "personagem");

            migrationBuilder.AddPrimaryKey(
                name: "PK_personagem",
                table: "personagem",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_personagem",
                table: "personagem");

            migrationBuilder.RenameTable(
                name: "personagem",
                newName: "myApp");

            migrationBuilder.AddPrimaryKey(
                name: "PK_myApp",
                table: "myApp",
                column: "Id");
        }
    }
}
