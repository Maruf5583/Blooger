using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blogger.Migrations
{
    /// <inheritdoc />
    public partial class FixDbContextAndTableNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Posts_Categoriess_CategoryId",
                table: "Posts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Categoriess",
                table: "Categoriess");

            migrationBuilder.RenameTable(
                name: "Categoriess",
                newName: "Categories");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categories",
                table: "Categories",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Posts_Categories_CategoryId",
                table: "Posts",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Posts_Categories_CategoryId",
                table: "Posts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Categories",
                table: "Categories");

            migrationBuilder.RenameTable(
                name: "Categories",
                newName: "Categoriess");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categoriess",
                table: "Categoriess",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Posts_Categoriess_CategoryId",
                table: "Posts",
                column: "CategoryId",
                principalTable: "Categoriess",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
