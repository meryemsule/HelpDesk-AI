using Microsoft.EntityFrameworkCore.Migrations;

namespace ChatBotApi.Migrations;

public partial class AddReplyMetadata : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.AddColumn<string>(name: "ReplyJson", table: "ChatMessages", type: "nvarchar(max)", nullable: true);

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropColumn(name: "ReplyJson", table: "ChatMessages");
}
