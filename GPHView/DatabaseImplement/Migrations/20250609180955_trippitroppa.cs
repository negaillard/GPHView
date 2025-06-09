using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DatabaseImplement.Migrations
{
    /// <inheritdoc />
    public partial class trippitroppa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
			migrationBuilder.AlterColumn<DateTime>(
	            name: "dateSign",
	            table: "Months",
	            type: "datetime2",
	            nullable: true,
	            oldClrType: typeof(DateTime),
	            oldType: "datetime2");
		}

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
