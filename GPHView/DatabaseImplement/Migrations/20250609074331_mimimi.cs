using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DatabaseImplement.Migrations
{
    /// <inheritdoc />
    public partial class mimimi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "HoursNum",
                table: "Months",
                newName: "ZachHours");

            migrationBuilder.RenameColumn(
                name: "Hours",
                table: "Gphs",
                newName: "ZachHours");

            migrationBuilder.AddColumn<int>(
                name: "ExamHours",
                table: "Months",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "KonsHours",
                table: "Months",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LabHours",
                table: "Months",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LecHours",
                table: "Months",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PractHours",
                table: "Months",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ExamHours",
                table: "Gphs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "KonsHours",
                table: "Gphs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LabHours",
                table: "Gphs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LecHours",
                table: "Gphs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PractHours",
                table: "Gphs",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExamHours",
                table: "Months");

            migrationBuilder.DropColumn(
                name: "KonsHours",
                table: "Months");

            migrationBuilder.DropColumn(
                name: "LabHours",
                table: "Months");

            migrationBuilder.DropColumn(
                name: "LecHours",
                table: "Months");

            migrationBuilder.DropColumn(
                name: "PractHours",
                table: "Months");

            migrationBuilder.DropColumn(
                name: "ExamHours",
                table: "Gphs");

            migrationBuilder.DropColumn(
                name: "KonsHours",
                table: "Gphs");

            migrationBuilder.DropColumn(
                name: "LabHours",
                table: "Gphs");

            migrationBuilder.DropColumn(
                name: "LecHours",
                table: "Gphs");

            migrationBuilder.DropColumn(
                name: "PractHours",
                table: "Gphs");

            migrationBuilder.RenameColumn(
                name: "ZachHours",
                table: "Months",
                newName: "HoursNum");

            migrationBuilder.RenameColumn(
                name: "ZachHours",
                table: "Gphs",
                newName: "Hours");
        }
    }
}
