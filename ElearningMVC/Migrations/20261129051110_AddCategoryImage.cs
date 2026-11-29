using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElearningMvc.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Categories",
                type: "nvarchar(max)",
                nullable: true);

            // Existing categories get the template's category images (cat-1 to cat-4), in creation order.
            migrationBuilder.Sql(@"
                WITH Ordered AS (
                    SELECT Id, ROW_NUMBER() OVER (ORDER BY Id) AS RowNo
                    FROM Categories
                )
                UPDATE c
                SET ImageUrl = CONCAT('img/cat-', o.RowNo, '.jpg')
                FROM Categories c
                JOIN Ordered o ON o.Id = c.Id
                WHERE o.RowNo <= 4 AND c.ImageUrl IS NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Categories");
        }
    }
}
