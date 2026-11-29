using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElearningMvc.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseReviews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReviewCount",
                table: "Courses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CourseReviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    AppUserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseReviews", x => x.Id);
                    table.CheckConstraint("CK_CourseReviews_Rating", "[Rating] BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "FK_CourseReviews_AspNetUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CourseReviews_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CourseReviews_AppUserId",
                table: "CourseReviews",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseReviews_CourseId_AppUserId",
                table: "CourseReviews",
                columns: new[] { "CourseId", "AppUserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CourseReviews_IsApproved_SubmittedAt",
                table: "CourseReviews",
                columns: new[] { "IsApproved", "SubmittedAt" });

            // Ratings now come from approved reviews only; the hand-entered values no longer mean anything.
            migrationBuilder.Sql("UPDATE Courses SET Rating = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CourseReviews");

            migrationBuilder.DropColumn(
                name: "ReviewCount",
                table: "Courses");
        }
    }
}
