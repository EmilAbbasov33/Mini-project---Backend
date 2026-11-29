using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElearningMvc.Migrations
{
    /// <inheritdoc />
    public partial class AddUserOccupation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "JobTitle",
                table: "AspNetUsers",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Occupation",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Demo students keep the professions they already had on the testimonials.
            migrationBuilder.Sql("UPDATE AspNetUsers SET Occupation = 2, JobTitle = N'UI/UX Dizayner' WHERE NormalizedEmail = 'LEYLA.KERIMOVA@ELEARNING.COM' AND Occupation = 0 AND JobTitle IS NULL;");
            migrationBuilder.Sql("UPDATE AspNetUsers SET Occupation = 2, JobTitle = N'Junior Software Developer' WHERE NormalizedEmail = 'ELI.HUSEYNOV@ELEARNING.COM' AND Occupation = 0 AND JobTitle IS NULL;");
            migrationBuilder.Sql("UPDATE AspNetUsers SET Occupation = 2, JobTitle = N'Frontend Mühəndisi' WHERE NormalizedEmail = 'MURAD.RZAYEV@ELEARNING.COM' AND Occupation = 0 AND JobTitle IS NULL;");
            migrationBuilder.Sql("UPDATE AspNetUsers SET Occupation = 2, JobTitle = N'Rəqəmsal Marketinq Mütəxəssisi' WHERE NormalizedEmail = 'NIGAR.ALIYEVA@ELEARNING.COM' AND Occupation = 0 AND JobTitle IS NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JobTitle",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Occupation",
                table: "AspNetUsers");
        }
    }
}
