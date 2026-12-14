using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Meetups.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261214152208_AddMeetupOwner : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "OwnerId",
            table: "Meetups",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.CreateIndex(
            name: "IX_Meetups_OwnerId",
            table: "Meetups",
            column: "OwnerId");

        migrationBuilder.AddForeignKey(
            name: "FK_Meetups_Accounts_OwnerId",
            table: "Meetups",
            column: "OwnerId",
            principalTable: "Accounts",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Meetups_Accounts_OwnerId",
            table: "Meetups");

        migrationBuilder.DropIndex(
            name: "IX_Meetups_OwnerId",
            table: "Meetups");

        migrationBuilder.DropColumn(
            name: "OwnerId",
            table: "Meetups");
    }
}
