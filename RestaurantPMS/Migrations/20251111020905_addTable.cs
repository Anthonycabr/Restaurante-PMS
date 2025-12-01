using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantPMS.Migrations
{
    /// <inheritdoc />
    public partial class addTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Table_Employee_EmployeeId",
                table: "Table");

            migrationBuilder.DropIndex(
                name: "IX_Table_EmployeeId",
                table: "Table");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "Table");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmployeeId",
                table: "Table",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Table_EmployeeId",
                table: "Table",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Table_Employee_EmployeeId",
                table: "Table",
                column: "EmployeeId",
                principalTable: "Employee",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
