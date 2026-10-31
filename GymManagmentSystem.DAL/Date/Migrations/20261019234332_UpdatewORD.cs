using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymManagmentSystem.DAL.Date.Migrations
{
    /// <inheritdoc />
    public partial class UpdatewORD : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "endaDateCheck",
                table: "Sessions");

            migrationBuilder.RenameColumn(
                name: "StarDate",
                table: "Sessions",
                newName: "StartDate");

            migrationBuilder.RenameColumn(
                name: "EndaDate",
                table: "Sessions",
                newName: "EndDate");

            migrationBuilder.AddCheckConstraint(
                name: "endDateCheck",
                table: "Sessions",
                sql: "EndDate > StartDate ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "endDateCheck",
                table: "Sessions");

            migrationBuilder.RenameColumn(
                name: "StartDate",
                table: "Sessions",
                newName: "StarDate");

            migrationBuilder.RenameColumn(
                name: "EndDate",
                table: "Sessions",
                newName: "EndaDate");

            migrationBuilder.AddCheckConstraint(
                name: "endaDateCheck",
                table: "Sessions",
                sql: "EndaDate > StarDate ");
        }
    }
}
