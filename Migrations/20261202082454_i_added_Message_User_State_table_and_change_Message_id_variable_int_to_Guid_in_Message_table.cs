using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MYAcademy_IdentityEmailProject.Migrations;

/// <inheritdoc />
public partial class i_added_Message_User_State_table_and_change_Message_id_variable_int_to_Guid_in_Message_table : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropPrimaryKey(
            name: "PK_Messages",
            table: "Messages");

        migrationBuilder.DropColumn(
            name: "DeletedByReceiver",
            table: "Messages");

        migrationBuilder.DropColumn(
            name: "DeletedBySender",
            table: "Messages");

        migrationBuilder.DropColumn(
            name: "IsDraft",
            table: "Messages");

        migrationBuilder.DropColumn(
            name: "IsRead",
            table: "Messages");

        migrationBuilder.DropColumn(
            name: "IsStarred",
            table: "Messages");

        migrationBuilder.DropColumn(
            name: "PurgedByReceiver",
            table: "Messages");

        migrationBuilder.DropColumn(
            name: "PurgedBySender",
            table: "Messages");

        migrationBuilder.DropColumn(
            name: "MessageId",
            table: "Messages");

        migrationBuilder.AddColumn<int>(
            name: "Status",
            table: "Messages",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<Guid>(
            name: "Id",
            table: "Messages",
            type: "uniqueidentifier",
            nullable: false,
            defaultValueSql: "NEWID()");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Messages",
            table: "Messages",
            column: "Id");

        migrationBuilder.CreateTable(
            name: "MessageUserStates",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MessageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AppUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                IsRead = table.Column<bool>(type: "bit", nullable: false),
                IsStarred = table.Column<bool>(type: "bit", nullable: false),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MessageUserStates", x => x.Id);
                table.ForeignKey(
                    name: "FK_MessageUserStates_AspNetUsers_AppUserId",
                    column: x => x.AppUserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MessageUserStates_Messages_MessageId",
                    column: x => x.MessageId,
                    principalTable: "Messages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_MessageUserStates_AppUserId",
            table: "MessageUserStates",
            column: "AppUserId");

        migrationBuilder.CreateIndex(
            name: "IX_MessageUserStates_MessageId_AppUserId",
            table: "MessageUserStates",
            columns: new[] { "MessageId", "AppUserId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "MessageUserStates");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Messages",
            table: "Messages");

        migrationBuilder.DropColumn(
            name: "Id",
            table: "Messages");

        migrationBuilder.DropColumn(
            name: "Status",
            table: "Messages");

        migrationBuilder.AddColumn<int>(
            name: "MessageId",
            table: "Messages",
            type: "int",
            nullable: false)
            .Annotation("SqlServer:Identity", "1, 1");

        migrationBuilder.AddColumn<bool>(
            name: "DeletedByReceiver",
            table: "Messages",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "DeletedBySender",
            table: "Messages",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "IsDraft",
            table: "Messages",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "IsRead",
            table: "Messages",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "IsStarred",
            table: "Messages",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "PurgedByReceiver",
            table: "Messages",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "PurgedBySender",
            table: "Messages",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddPrimaryKey(
            name: "PK_Messages",
            table: "Messages",
            column: "MessageId");
    }
}
