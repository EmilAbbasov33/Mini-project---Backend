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
}
