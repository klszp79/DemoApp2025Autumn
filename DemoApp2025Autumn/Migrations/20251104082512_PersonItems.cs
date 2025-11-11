using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DemoApp2025Autumn.App.Migrations
{
    /// <inheritdoc />
    public partial class PersonItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PersonId",
                table: "Items",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Items_PersonId",
                table: "Items",
                column: "PersonId");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_People_PersonId",
                table: "Items",
                column: "PersonId",
                principalTable: "People",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_People_PersonId",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "IX_Items_PersonId",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "PersonId",
                table: "Items");
        }
    }
}
