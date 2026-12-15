using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MYAcademy_IdentityEmailProject.Migrations
{
    /// <inheritdoc />
    public partial class i_changed_name_of_the_MessageCategory_table_to_MessageCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MessageCategory_Categories_CategoryId",
                table: "MessageCategory");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageCategory_Messages_MessageId",
                table: "MessageCategory");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MessageCategory",
                table: "MessageCategory");

            migrationBuilder.RenameTable(
                name: "MessageCategory",
                newName: "MessageCategories");

            migrationBuilder.RenameIndex(
                name: "IX_MessageCategory_CategoryId",
                table: "MessageCategories",
                newName: "IX_MessageCategories_CategoryId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MessageCategories",
                table: "MessageCategories",
                columns: new[] { "MessageId", "CategoryId" });

            migrationBuilder.AddForeignKey(
                name: "FK_MessageCategories_Categories_CategoryId",
                table: "MessageCategories",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MessageCategories_Messages_MessageId",
                table: "MessageCategories",
                column: "MessageId",
                principalTable: "Messages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MessageCategories_Categories_CategoryId",
                table: "MessageCategories");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageCategories_Messages_MessageId",
                table: "MessageCategories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MessageCategories",
                table: "MessageCategories");

            migrationBuilder.RenameTable(
                name: "MessageCategories",
                newName: "MessageCategory");

            migrationBuilder.RenameIndex(
                name: "IX_MessageCategories_CategoryId",
                table: "MessageCategory",
                newName: "IX_MessageCategory_CategoryId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MessageCategory",
                table: "MessageCategory",
                columns: new[] { "MessageId", "CategoryId" });

            migrationBuilder.AddForeignKey(
                name: "FK_MessageCategory_Categories_CategoryId",
                table: "MessageCategory",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MessageCategory_Messages_MessageId",
                table: "MessageCategory",
                column: "MessageId",
                principalTable: "Messages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
