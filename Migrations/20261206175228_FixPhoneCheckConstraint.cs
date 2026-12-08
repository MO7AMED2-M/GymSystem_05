using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymSystem_01.Migrations
{
    /// <inheritdoc />
    public partial class FixPhoneCheckConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CHK_GymUser_Phone1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "CHK_GymUser_Phone",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "CHK_GymUser_Phone1",
                table: "Trainers",
                sql: "LEN(Phone) = 11 AND Phone NOT LIKE '%[^0-9]%' AND (Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%')");

            migrationBuilder.AddCheckConstraint(
                name: "CHK_GymUser_Phone",
                table: "Members",
                sql: "LEN(Phone) = 11 AND Phone NOT LIKE '%[^0-9]%' AND (Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CHK_GymUser_Phone1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "CHK_GymUser_Phone",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "CHK_GymUser_Phone1",
                table: "Trainers",
                sql: "LEN(Phone) = 11 AND (Phone Like '010' or Phone Like '011' or Phone Like '012' or Phone Like '015') ");

            migrationBuilder.AddCheckConstraint(
                name: "CHK_GymUser_Phone",
                table: "Members",
                sql: "LEN(Phone) = 11 AND (Phone Like '010' or Phone Like '011' or Phone Like '012' or Phone Like '015') ");
        }
    }
}
