using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElearningMvc.Migrations
{
    /// <inheritdoc />
    public partial class SyncCourseStudentCounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Student counts were invented demo numbers; make them equal to the real enrollments.
            migrationBuilder.Sql(
                "UPDATE Courses SET StudentCount = (SELECT COUNT(*) FROM Enrollments e WHERE e.CourseId = Courses.Id AND e.Status <> N'Cancelled')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
