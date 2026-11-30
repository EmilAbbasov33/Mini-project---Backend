using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElearningMvc.Migrations
{
    /// <inheritdoc />
    public partial class AddEnrollmentInstructor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InstructorId",
                table: "Enrollments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_InstructorId",
                table: "Enrollments",
                column: "InstructorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_Instructors_InstructorId",
                table: "Enrollments",
                column: "InstructorId",
                principalTable: "Instructors",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            // Existing enrollments of single-instructor courses get that instructor; with several it stays empty.
            migrationBuilder.Sql("""
                UPDATE e SET e.InstructorId = ci.InstructorId
                FROM Enrollments e
                JOIN CourseInstructors ci ON ci.CourseId = e.CourseId
                WHERE (SELECT COUNT(*) FROM CourseInstructors x WHERE x.CourseId = e.CourseId) = 1;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_Instructors_InstructorId",
                table: "Enrollments");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_InstructorId",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "InstructorId",
                table: "Enrollments");
        }
    }
}
