using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HR_PAYROLL.Migrations
{
    /// <inheritdoc />
    public partial class shiftstbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "shift_Id",
                table: "Employee",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Shifts",
                columns: table => new
                {
                    shift_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    shift_Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shifts", x => x.shift_Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Employee_shift_Id",
                table: "Employee",
                column: "shift_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Employee_Shifts_shift_Id",
                table: "Employee",
                column: "shift_Id",
                principalTable: "Shifts",
                principalColumn: "shift_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employee_Shifts_shift_Id",
                table: "Employee");

            migrationBuilder.DropTable(
                name: "Shifts");

            migrationBuilder.DropIndex(
                name: "IX_Employee_shift_Id",
                table: "Employee");

            migrationBuilder.DropColumn(
                name: "shift_Id",
                table: "Employee");
        }
    }
}
