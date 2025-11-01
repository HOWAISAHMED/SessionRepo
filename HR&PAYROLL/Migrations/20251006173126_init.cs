using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HR_PAYROLL.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Dept_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Department_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Dept_Id);
                });

            migrationBuilder.CreateTable(
                name: "EmploymentType",
                columns: table => new
                {
                    EmpTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmploymentType", x => x.EmpTypeId);
                });

            migrationBuilder.CreateTable(
                name: "Designations",
                columns: table => new
                {
                    Des_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Designition = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Dept_Id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Designations", x => x.Des_Id);
                    table.ForeignKey(
                        name: "FK_Designations_Departments_Dept_Id",
                        column: x => x.Dept_Id,
                        principalTable: "Departments",
                        principalColumn: "Dept_Id");
                });

            migrationBuilder.CreateTable(
                name: "Employee",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DOB = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Date_of_Joining = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Dept_Id = table.Column<int>(type: "int", nullable: false),
                    DepartmentsDept_Id = table.Column<int>(type: "int", nullable: false),
                    Des_Id = table.Column<int>(type: "int", nullable: false),
                    DesignationsDes_Id = table.Column<int>(type: "int", nullable: false),
                    EmpTypeId = table.Column<int>(type: "int", nullable: false),
                    EmploymentTypesEmpTypeId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employee", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employee_Departments_DepartmentsDept_Id",
                        column: x => x.DepartmentsDept_Id,
                        principalTable: "Departments",
                        principalColumn: "Dept_Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Employee_Designations_DesignationsDes_Id",
                        column: x => x.DesignationsDes_Id,
                        principalTable: "Designations",
                        principalColumn: "Des_Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Employee_EmploymentType_EmploymentTypesEmpTypeId",
                        column: x => x.EmploymentTypesEmpTypeId,
                        principalTable: "EmploymentType",
                        principalColumn: "EmpTypeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Designations_Dept_Id",
                table: "Designations",
                column: "Dept_Id");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employee");

            migrationBuilder.DropTable(
                name: "Designations");

            migrationBuilder.DropTable(
                name: "EmploymentType");

            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
