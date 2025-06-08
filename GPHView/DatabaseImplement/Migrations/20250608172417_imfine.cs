using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DatabaseImplement.Migrations
{
    /// <inheritdoc />
    public partial class imfine : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Hours",
                table: "Subjects",
                newName: "ZachHours");

            migrationBuilder.AddColumn<int>(
                name: "ExamHours",
                table: "Subjects",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "KonsHours",
                table: "Subjects",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LabHours",
                table: "Subjects",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LecHours",
                table: "Subjects",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PractHours",
                table: "Subjects",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExamHours",
                table: "Subjects");

            migrationBuilder.DropColumn(
                name: "KonsHours",
                table: "Subjects");

            migrationBuilder.DropColumn(
                name: "LabHours",
                table: "Subjects");

            migrationBuilder.DropColumn(
                name: "LecHours",
                table: "Subjects");

            migrationBuilder.DropColumn(
                name: "PractHours",
                table: "Subjects");

            migrationBuilder.RenameColumn(
                name: "ZachHours",
                table: "Subjects",
                newName: "Hours");
        }
    }
}
