using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LanManager.Data.Migrations
{
    /// <inheritdoc />
    public partial class Updateeventlogic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rows_Events_EventId",
                table: "Rows");

            migrationBuilder.AlterColumn<Guid>(
                name: "EventId",
                table: "Rows",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Rows_Events_EventId",
                table: "Rows",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rows_Events_EventId",
                table: "Rows");

            migrationBuilder.AlterColumn<Guid>(
                name: "EventId",
                table: "Rows",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_Rows_Events_EventId",
                table: "Rows",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "Id");
        }
    }
}
