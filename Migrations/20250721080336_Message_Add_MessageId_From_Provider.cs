using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmsProvider.Migrations
{
    /// <inheritdoc />
    public partial class Message_Add_MessageId_From_Provider : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MessageId",
                table: "Messages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MessageId",
                table: "Messages");
        }
    }
}
