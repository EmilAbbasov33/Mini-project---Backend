using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElearningMvc.Migrations
{
    /// <inheritdoc />
    public partial class AddFourthTestimonial : Migration
    {
        /// <summary>Fixes name/photo pairs of the first two testimonials and adds the fourth one (data only, no schema change).</summary>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Testimonials SET ClientName = N'Leyla Kərimova', Profession = N'UI/UX Dizayner', Comment = N'Praktiki tapşırıqlar və rəylər inanılmaz dərəcədə faydalı oldu. Hamıya tövsiyə edirəm!' WHERE ImageUrl = 'img/testimonial-1.jpg' AND ClientName = N'Əli Hüseynov'");
            migrationBuilder.Sql("UPDATE Testimonials SET ClientName = N'Əli Hüseynov', Profession = N'Junior Software Developer', Comment = N'Bu platformadakı dərslər sayəsində ilk proqramçı işimi tapdım! Müəllimlər hər detalı incəliyinə qədər izah edirlər.' WHERE ImageUrl = 'img/testimonial-2.jpg' AND ClientName = N'Leyla Kərimova'");
            migrationBuilder.Sql("INSERT INTO Testimonials (ClientName, Profession, Comment, ImageUrl, IsActive, CreatedAt) SELECT N'Nigar Əliyeva', N'Rəqəmsal Marketinq Mütəxəssisi', N'SEO və sosial şəbəkə kurslarından sonra ilk müştərilərimi qazandım. Dərslər real nümunələrlə zəngindir.', 'img/testimonial-4.jpg', 1, SYSUTCDATETIME() WHERE EXISTS (SELECT 1 FROM Testimonials) AND NOT EXISTS (SELECT 1 FROM Testimonials WHERE ImageUrl = 'img/testimonial-4.jpg')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM Testimonials WHERE ImageUrl = 'img/testimonial-4.jpg' AND ClientName = N'Nigar Əliyeva'");
            migrationBuilder.Sql("UPDATE Testimonials SET ClientName = N'Əli Hüseynov', Profession = N'Junior Software Developer', Comment = N'Bu platformadakı dərslər sayəsində ilk proqramçı işimi tapdım! Müəllimlər hər detalı incəliyinə qədər izah edirlər.' WHERE ImageUrl = 'img/testimonial-1.jpg' AND ClientName = N'Leyla Kərimova'");
            migrationBuilder.Sql("UPDATE Testimonials SET ClientName = N'Leyla Kərimova', Profession = N'UI/UX Dizayner', Comment = N'Praktiki tapşırıqlar və rəylər inanılmaz dərəcədə faydalı oldu. Hamıya tövsiyə edirəm!' WHERE ImageUrl = 'img/testimonial-2.jpg' AND ClientName = N'Əli Hüseynov'");
        }
    }
}
