using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HR_PAYROLL.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employee_Departments_DepartmentsDept_Id",
                table: "Employee");

            migrationBuilder.DropForeignKey(
                name: "FK_Employee_Designations_DesignationsDes_Id",
                table: "Employee");

            migrationBuilder.DropForeignKey(
                name: "FK_Employee_EmploymentType_EmploymentTypesEmpTypeId",
                table: "Employee");

            migrationBuilder.DropIndex(
                name: "IX_Employee_DepartmentsDept_Id",
                table: "Employee");

            migrationBuilder.DropIndex(
                name: "IX_Employee_DesignationsDes_Id",
                table: "Employee");

            migrationBuilder.DropIndex(
                name: "IX_Employee_EmploymentTypesEmpTypeId",
                table: "Employee");

            migrationBuilder.DropColumn(
                name: "DepartmentsDept_Id",
                table: "Employee");

            migrationBuilder.DropColumn(
                name: "DesignationsDes_Id",
                table: "Employee");

            migrationBuilder.DropColumn(
                name: "EmploymentTypesEmpTypeId",
                table: "Employee");

            migrationBuilder.CreateIndex(
                name: "IX_Employee_Dept_Id",
                table: "Employee",
                column: "Dept_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Employee_Des_Id",
                table: "Employee",
                column: "Des_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Employee_EmpTypeId",
                table: "Employee",
                column: "EmpTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Employee_Departments_Dept_Id",
                table: "Employee",
                column: "Dept_Id",
                principalTable: "Departments",
                principalColumn: "Dept_Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Employee_Designations_Des_Id",
                table: "Employee",
                column: "Des_Id",
                principalTable: "Designations",
                principalColumn: "Des_Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Employee_EmploymentType_EmpTypeId",
                table: "Employee",
                column: "EmpTypeId",
                principalTable: "EmploymentType",
                principalColumn: "EmpTypeId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employee_Departments_Dept_Id",
                table: "Employee");

            migrationBuilder.DropForeignKey(
                name: "FK_Employee_Designations_Des_Id",
                table: "Employee");

            migrationBuilder.DropForeignKey(
                name: "FK_Employee_EmploymentType_EmpTypeId",
                table: "Employee");

            migrationBuilder.DropIndex(
                name: "IX_Employee_Dept_Id",
                table: "Employee");

            migrationBuilder.DropIndex(
                name: "IX_Employee_Des_Id",
                table: "Employee");

            migrationBuilder.DropIndex(
                name: "IX_Employee_EmpTypeId",
                table: "Employee");

            migrationBuilder.AddColumn<int>(
                name: "DepartmentsDept_Id",
                table: "Employee",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DesignationsDes_Id",
                table: "Employee",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EmploymentTypesEmpTypeId",
                table: "Employee",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Employee_DepartmentsDept_Id",
                table: "Employee",
                column: "DepartmentsDept_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Employee_DesignationsDes_Id",
                table: "Employee",
                column: "DesignationsDes_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Employee_EmploymentTypesEmpTypeId",
                table: "Employee",
                column: "EmploymentTypesEmpTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Employee_Departments_DepartmentsDept_Id",
                table: "Employee",
                column: "DepartmentsDept_Id",
                principalTable: "Departments",
                principalColumn: "Dept_Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Employee_Designations_DesignationsDes_Id",
                table: "Employee",
                column: "DesignationsDes_Id",
                principalTable: "Designations",
                principalColumn: "Des_Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Employee_EmploymentType_EmploymentTypesEmpTypeId",
                table: "Employee",
                column: "EmploymentTypesEmpTypeId",
                principalTable: "EmploymentType",
                principalColumn: "EmpTypeId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
