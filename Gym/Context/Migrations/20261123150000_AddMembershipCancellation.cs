using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gym.Context.Migrations;

public partial class AddMembershipCancellation : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsCancelled",
            table: "MemberShip",
            type: "bit",
            nullable: false,
            defaultValue: false);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IsCancelled",
            table: "MemberShip");
    }
}
