using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;

namespace ElearningMvc.Models.Mapping;

/// <summary>
/// Entity &lt;-&gt; form model mapping in one place.
/// <c>ToInputModel</c> fills an edit form; <c>ApplyTo</c> copies the editable fields back.
/// Images are handled separately (see <see cref="Services.ImageReplacement"/>), so they are not mapped here.
/// </summary>
public static class InputModelMappings
{
    public static CategoryInputModel ToInputModel(this Category category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Description = category.Description,
        IsActive = category.IsActive
    };

    public static void ApplyTo(this CategoryInputModel model, Category category)
    {
        category.Name = model.Name;
        category.Description = model.Description;
        category.IsActive = model.IsActive;
    }

    public static InstructorInputModel ToInputModel(this Instructor instructor) => new()
    {
        Id = instructor.Id,
        FullName = instructor.FullName,
        Designation = instructor.Designation,
        Bio = instructor.Bio,
        ExistingImageUrl = instructor.ImageUrl,
        FacebookUrl = instructor.FacebookUrl,
        TwitterUrl = instructor.TwitterUrl,
        InstagramUrl = instructor.InstagramUrl,
        ShowOnHomePage = instructor.ShowOnHomePage
    };

    public static void ApplyTo(this InstructorInputModel model, Instructor instructor)
    {
        instructor.FullName = model.FullName;
        instructor.Designation = model.Designation;
        instructor.Bio = model.Bio;
        instructor.FacebookUrl = model.FacebookUrl;
        instructor.TwitterUrl = model.TwitterUrl;
        instructor.InstagramUrl = model.InstagramUrl;
        instructor.ShowOnHomePage = model.ShowOnHomePage;
    }

    public static CourseInputModel ToInputModel(this Course course) => new()
    {
        Id = course.Id,
        Title = course.Title,
        Description = course.Description,
        Price = course.Price,
        DurationHours = course.DurationHours,
        ExistingImageUrl = course.ImageUrl,
        Rating = course.Rating,
        IsPopular = course.IsPopular,
        IsPublished = course.IsPublished,
        HasCertificate = course.HasCertificate,
        Format = course.Format,
        AccessText = course.AccessText,
        CategoryId = course.CategoryId,
        InstructorId = course.InstructorId
    };

    public static void ApplyTo(this CourseInputModel model, Course course)
    {
        course.Title = model.Title;
        course.Description = model.Description;
        course.Price = model.Price;
        course.DurationHours = model.DurationHours;
        course.Rating = model.Rating;
        course.IsPopular = model.IsPopular;
        course.IsPublished = model.IsPublished;
        course.HasCertificate = model.HasCertificate;
        course.Format = model.Format.Trim();
        course.AccessText = model.AccessText.Trim();
        course.CategoryId = model.CategoryId;
        course.InstructorId = model.InstructorId;
    }

    public static TestimonialInputModel ToInputModel(this Testimonial testimonial) => new()
    {
        Id = testimonial.Id,
        ClientName = testimonial.ClientName,
        Profession = testimonial.Profession,
        Comment = testimonial.Comment,
        ExistingImageUrl = testimonial.ImageUrl,
        IsActive = testimonial.IsActive
    };

    public static void ApplyTo(this TestimonialInputModel model, Testimonial testimonial)
    {
        testimonial.ClientName = model.ClientName;
        testimonial.Profession = model.Profession;
        testimonial.Comment = model.Comment;
        testimonial.IsActive = model.IsActive;
    }

    public static ContactMessage ToEntity(this ContactMessageInputModel model) => new()
    {
        Name = model.Name,
        Email = model.Email,
        Subject = model.Subject,
        Message = model.Message
    };

    public static SiteSettingInputModel ToInputModel(this SiteSetting s) => new()
    {
        Id = s.Id,
        Address = s.Address,
        Phone = s.Phone,
        Email = s.Email,
        TwitterUrl = s.TwitterUrl,
        FacebookUrl = s.FacebookUrl,
        YoutubeUrl = s.YoutubeUrl,
        LinkedinUrl = s.LinkedinUrl,
        CopyrightHolder = s.CopyrightHolder,
        CopyrightText = s.CopyrightText,
        NewsletterText = s.NewsletterText,
        AboutTitle = s.AboutTitle,
        AboutText = s.AboutText,
        ExistingAboutImageUrl = s.AboutImageUrl,
        AboutPoints = s.AboutPoints
    };

    public static void ApplyTo(this SiteSettingInputModel model, SiteSetting s)
    {
        s.Address = model.Address.Trim();
        s.Phone = model.Phone.Trim();
        s.Email = model.Email.Trim();
        s.TwitterUrl = string.IsNullOrWhiteSpace(model.TwitterUrl) ? null : model.TwitterUrl.Trim();
        s.FacebookUrl = string.IsNullOrWhiteSpace(model.FacebookUrl) ? null : model.FacebookUrl.Trim();
        s.YoutubeUrl = string.IsNullOrWhiteSpace(model.YoutubeUrl) ? null : model.YoutubeUrl.Trim();
        s.LinkedinUrl = string.IsNullOrWhiteSpace(model.LinkedinUrl) ? null : model.LinkedinUrl.Trim();
        s.CopyrightHolder = model.CopyrightHolder.Trim();
        s.CopyrightText = model.CopyrightText.Trim();
        s.NewsletterText = model.NewsletterText.Trim();
        s.AboutTitle = model.AboutTitle.Trim();
        s.AboutText = model.AboutText.Trim();
        s.AboutPoints = model.AboutPoints.Trim();
    }

    public static SliderItemInputModel ToInputModel(this SliderItem item) => new()
    {
        Id = item.Id,
        Subtitle = item.Subtitle,
        Title = item.Title,
        Text = item.Text,
        ExistingImageUrl = item.ImageUrl,
        PrimaryButtonText = item.PrimaryButtonText,
        PrimaryButtonUrl = item.PrimaryButtonUrl,
        SecondaryButtonText = item.SecondaryButtonText,
        SecondaryButtonUrl = item.SecondaryButtonUrl,
        SecondaryButtonGuestsOnly = item.SecondaryButtonGuestsOnly,
        DisplayOrder = item.DisplayOrder,
        IsActive = item.IsActive
    };

    public static void ApplyTo(this SliderItemInputModel model, SliderItem item)
    {
        item.Subtitle = model.Subtitle.Trim();
        item.Title = model.Title.Trim();
        item.Text = model.Text.Trim();
        item.PrimaryButtonText = model.PrimaryButtonText.Trim();
        item.PrimaryButtonUrl = model.PrimaryButtonUrl.Trim();
        item.SecondaryButtonText = string.IsNullOrWhiteSpace(model.SecondaryButtonText) ? null : model.SecondaryButtonText.Trim();
        item.SecondaryButtonUrl = string.IsNullOrWhiteSpace(model.SecondaryButtonUrl) ? null : model.SecondaryButtonUrl.Trim();
        item.SecondaryButtonGuestsOnly = model.SecondaryButtonGuestsOnly;
        item.DisplayOrder = model.DisplayOrder;
        item.IsActive = model.IsActive;
    }

    public static FeatureCardInputModel ToInputModel(this FeatureCard card) => new()
    {
        Id = card.Id,
        IconClass = card.IconClass,
        Title = card.Title,
        Text = card.Text,
        DisplayOrder = card.DisplayOrder,
        IsActive = card.IsActive
    };

    public static void ApplyTo(this FeatureCardInputModel model, FeatureCard card)
    {
        card.IconClass = model.IconClass.Trim();
        card.Title = model.Title.Trim();
        card.Text = model.Text.Trim();
        card.DisplayOrder = model.DisplayOrder;
        card.IsActive = model.IsActive;
    }
}
