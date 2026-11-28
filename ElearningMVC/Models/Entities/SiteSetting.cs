using System.ComponentModel.DataAnnotations.Schema;

namespace ElearningMvc.Models.Entities;

public class SiteSetting
{
    public int Id { get; set; }
    public string Address { get; set; } = "Bakı şəhəri, Azərbaycan";
    public string Phone { get; set; } = "+994 12 345 67 89";
    public string Email { get; set; } = "info@elearning.az";
    public string? TwitterUrl { get; set; } = "#";
    public string? FacebookUrl { get; set; } = "#";
    public string? YoutubeUrl { get; set; } = "#";
    public string? LinkedinUrl { get; set; } = "#";
    public string CopyrightHolder { get; set; } = "eLEARNING";
    public string CopyrightText { get; set; } = "Bütün hüquqlar qorunur.";
    public string NewsletterText { get; set; } = "Yeni kurslar və endirimlərdən ilk siz xəbərdar olun.";

    // About block (for Task 7)
    public string AboutTitle { get; set; } = "eLEARNING Platformasına Xoş Gəlmisiniz";
    public string AboutText { get; set; } = "Biz sizə ən qabaqcıl texnoloji bilikləri əlçatan və keyfiyyətli formada təqdim edirik. Məqsədimiz hər kəsin müasir əmək bazarında tələb olunan biliklərə yiyələnməsini təmin etməkdir.";
    public string AboutImageUrl { get; set; } = "img/about.jpg";
    public string AboutPoints { get; set; } = "Peşəkar Təlimçilər\nDaimi Dəstək və Mentorluq\nSertifikat Təminatı\nReal Layihələr Üzərində Təcrübə";

    [NotMapped]
    public IReadOnlyList<string> AboutPointList =>
        string.IsNullOrWhiteSpace(AboutPoints)
            ? []
            : AboutPoints.Split(["\r\n", "\r", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
