using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElearningMvc.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseDisplayFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccessText",
                table: "Courses",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "Tam kurs və ömürlük giriş");

            migrationBuilder.AddColumn<string>(
                name: "Format",
                table: "Courses",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Onlayn");

            migrationBuilder.AddColumn<bool>(
                name: "HasCertificate",
                table: "Courses",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPublished",
                table: "Courses",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccessText",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "Format",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "HasCertificate",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "IsPublished",
                table: "Courses");
        }
    }
}
