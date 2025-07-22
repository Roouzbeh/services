using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmsProvider.Migrations
{
    /// <inheritdoc />
    public partial class db_add_delivertime_in_message : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeliverTime",
                table: "Messages",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliverTime",
                table: "Messages");
        }
    }
}
