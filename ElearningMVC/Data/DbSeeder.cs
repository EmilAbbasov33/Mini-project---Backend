using System.Security.Claims;
using ElearningMvc.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Data;

public static class DbSeeder
{
    public static async Task MigrateAndSeedAsync(IServiceProvider serviceProvider)
    {
        using (var scope = serviceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await context.Database.MigrateAsync();
        }

        await SeedAsync(serviceProvider);
    }

    /// <summary>Idempotent: every step only adds what is missing, so it is safe to run on each startup.</summary>
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();
        var configuration = scope.ServiceProvider.GetService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DbSeeder));

        await SeedRolesAsync(roleManager);
        await SeedRolePermissionsAsync(roleManager);
        await SeedAdminUserAsync(userManager, configuration, logger);
        await SeedMemberUsersAsync(userManager, configuration, logger);

        var env = scope.ServiceProvider.GetService<IHostEnvironment>();
        if (env?.IsDevelopment() == true || configuration?.GetValue<bool>("Seed:DemoAccounts") == true)
        {
            await SeedDemoAccountsAsync(userManager, configuration, logger);
        }

        await SeedCatalogAsync(context);
        await SeedReviewsAsync(context);
        await SeedReviewerEnrollmentsAsync(context);
        await SeedSupportRequestsAsync(context);
    }

    private static async Task SeedRolesAsync(RoleManager<AppRole> roleManager)
    {
        var defaultRoles = new List<(string Name, string Description)>
        {
            (nameof(Roles.SuperAdmin), "Bütün sistemə tam nəzarət və idarəetmə səlahiyyəti"),
            (nameof(Roles.Instructor), "Kurs və tədris materiallarını idarə etmək səlahiyyəti"),
            (nameof(Roles.Member), "Saytda qeydiyyatdan keçmiş standart tələbə")
        };

        foreach (var (name, desc) in defaultRoles)
        {
            if (!await roleManager.RoleExistsAsync(name))
            {
                await roleManager.CreateAsync(new AppRole(name, desc));
            }
        }
    }

    /// <summary>
    /// Replaces the old single "Manage" permission claims with the split ones (view, create, edit, delete),
    /// so a role keeps exactly what it could do before. Nothing is left to do once no old claim remains.
    /// </summary>
    private static async Task MigrateLegacyPermissionsAsync(RoleManager<AppRole> roleManager)
    {
        foreach (var role in await roleManager.Roles.ToListAsync())
        {
            var claims = (await roleManager.GetClaimsAsync(role)).Where(c => c.Type == AppClaimTypes.Permission).ToList();
            var owned = claims.Select(c => c.Value).ToHashSet();

            foreach (var old in claims.Where(c => Permissions.Legacy.ContainsKey(c.Value)))
            {
                await roleManager.RemoveClaimAsync(role, old);
                foreach (var replacement in Permissions.Legacy[old.Value].Where(owned.Add))
                {
                    await roleManager.AddClaimAsync(role, new Claim(AppClaimTypes.Permission, replacement));
                }
            }
        }
    }

    private static async Task SeedRolePermissionsAsync(RoleManager<AppRole> roleManager)
    {
        await MigrateLegacyPermissionsAsync(roleManager);

        // SuperAdmin always holds every permission.
        var adminRole = await roleManager.FindByNameAsync(nameof(Roles.SuperAdmin));
        if (adminRole != null)
        {
            var existingClaims = await roleManager.GetClaimsAsync(adminRole);
            var existingClaimValues = existingClaims.Where(c => c.Type == AppClaimTypes.Permission).Select(c => c.Value).ToHashSet();

            foreach (var permission in Permissions.GetAllPermissions())
            {
                if (!existingClaimValues.Contains(permission))
                {
                    await roleManager.AddClaimAsync(adminRole, new Claim(AppClaimTypes.Permission, permission));
                }
            }
        }

        // Default permissions for Instructor, applied only while the role has none,
        // so changes an admin makes later are never overwritten.
        var instructorRole = await roleManager.FindByNameAsync(nameof(Roles.Instructor));
        if (instructorRole != null &&
            !(await roleManager.GetClaimsAsync(instructorRole)).Any(c => c.Type == AppClaimTypes.Permission))
        {
            foreach (var permission in new[] { Permissions.Courses.View, Permissions.Courses.Create, Permissions.Courses.Edit })
            {
                await roleManager.AddClaimAsync(instructorRole, new Claim(AppClaimTypes.Permission, permission));
            }
        }
    }

    /// <summary>The password must come from configuration (user-secrets in development, environment in production).</summary>
    private static async Task SeedAdminUserAsync(UserManager<AppUser> userManager, IConfiguration? configuration, ILogger logger)
    {
        const string adminEmail = "admin@elearning.com";
        var adminPassword = configuration?["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(adminPassword))
        {
            logger.LogWarning("Seed:AdminPassword is not configured; the default SuperAdmin account was not created.");
        }
        else if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            await EnsureUserWithRoleAsync(
                userManager, logger,
                userName: adminEmail,
                email: adminEmail,
                fullName: "Sistem Admini",
                role: nameof(Roles.SuperAdmin),
                password: adminPassword);
        }
    }

    /// <summary>
    /// Demo students (the people in the testimonials) with the Member role. They share one password that must come from
    /// configuration (Seed:MemberPassword); without it no account is created. Existing accounts are never touched.
    /// </summary>
    private static async Task SeedMemberUsersAsync(UserManager<AppUser> userManager, IConfiguration? configuration, ILogger logger)
    {
        var password = configuration?["Seed:MemberPassword"];
        if (string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Seed:MemberPassword is not configured; the demo student accounts were not created.");
            return;
        }

        var students = new (string FullName, string Email, string Picture, string JobTitle)[]
        {
            ("Leyla Kərimova", "leyla.kerimova@elearning.com", "img/testimonial-1.jpg", "UI/UX Dizayner"),
            ("Əli Hüseynov", "eli.huseynov@elearning.com", "img/testimonial-2.jpg", "Junior Software Developer"),
            ("Murad Rzayev", "murad.rzayev@elearning.com", "img/testimonial-3.jpg", "Frontend Mühəndisi"),
            ("Nigar Əliyeva", "nigar.aliyeva@elearning.com", "img/testimonial-4.jpg", "Rəqəmsal Marketinq Mütəxəssisi")
        };

        foreach (var (fullName, email, picture, jobTitle) in students)
        {
            await EnsureUserWithRoleAsync(
                userManager, logger,
                userName: email,
                email: email,
                fullName: fullName,
                role: nameof(Roles.Member),
                password: password,
                pictureUrl: picture,
                occupation: OccupationStatus.Working,
                jobTitle: jobTitle);
        }
    }

    /// <summary>
    /// Role-specific demo accounts (Development or Seed:DemoAccounts=true only).
    /// Password is read from Seed:DemoPassword (user-secrets / environment).
    /// </summary>
    private static async Task SeedDemoAccountsAsync(UserManager<AppUser> userManager, IConfiguration? configuration, ILogger logger)
    {
        var password = configuration?["Seed:DemoPassword"];
        if (string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Seed:DemoPassword is not configured; the demo role accounts were not created.");
            return;
        }

        (string UserName, string Email, string FullName, string Role)[] demos =
        [
            ("superadmin-demo", "superadmin-demo@elearning.test", "Demo SuperAdmin", nameof(Roles.SuperAdmin)),
            ("instructor-demo", "instructor-demo@elearning.test", "Demo Təlimçi", nameof(Roles.Instructor)),
            ("member-demo", "member-demo@elearning.test", "Demo Tələbə", nameof(Roles.Member))
        ];

        foreach (var (userName, email, fullName, role) in demos)
        {
            await EnsureUserWithRoleAsync(userManager, logger, userName, email, fullName, role, password);
        }
    }

    private static async Task EnsureUserWithRoleAsync(
        UserManager<AppUser> userManager,
        ILogger logger,
        string userName,
        string email,
        string fullName,
        string role,
        string password,
        string? pictureUrl = null,
        OccupationStatus occupation = OccupationStatus.NotSpecified,
        string? jobTitle = null)
    {
        if (await userManager.FindByEmailAsync(email) != null || await userManager.FindByNameAsync(userName) != null)
        {
            return;
        }

        var user = new AppUser
        {
            UserName = userName,
            Email = email,
            FullName = fullName,
            ProfilePictureUrl = pictureUrl,
            Occupation = occupation,
            JobTitle = jobTitle,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, role);
        }
        else
        {
            logger.LogError("Seeded account {Email} could not be created: {Errors}", email,
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }

    /// <summary>Demo content, inserted only into empty tables.</summary>
    private static async Task SeedCatalogAsync(AppDbContext context)
    {
        await SeedCategoriesAsync(context);
        await SeedInstructorsAsync(context);
        await SeedCoursesAsync(context);
        await SeedTestimonialsAsync(context);
        await SeedSiteSettingsAsync(context);
        await SeedSliderAsync(context);
        await SeedFeatureCardsAsync(context);
    }

    private static async Task SeedCategoriesAsync(AppDbContext context)
    {
        if (await context.Categories.AnyAsync()) return;

        var categories = new List<Category>
        {
            new() { Name = "Veb Proqramlaşdırma", Description = "Backend və Full-Stack texnologiyaları", ImageUrl = "img/cat-1.jpg" },
            new() { Name = "Qrafik və UI/UX Dizayn", Description = "Figma, Adobe XD və müasir interfeyslər", ImageUrl = "img/cat-2.jpg" },
            new() { Name = "Mobil Tətbiqlər", Description = "Flutter, iOS və Android inkişafı", ImageUrl = "img/cat-3.jpg" },
            new() { Name = "Rəqəmsal Marketinq", Description = "SEO, SMM və brend idarəçiliyi", ImageUrl = "img/cat-4.jpg" }
        };
        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();
    }

    private static async Task SeedInstructorsAsync(AppDbContext context)
    {
        if (await context.Instructors.AnyAsync()) return;

        var instructors = new List<Instructor>
        {
            new()
            {
                FullName = "Cavid Bəşirov",
                Designation = "Senior .NET & Cloud Architect",
                Bio = "10+ il proqramlaşdırma və arxitektura təcrübəsinə malik baş mütəxəssis.",
                ImageUrl = "img/team-1.jpg",
                FacebookUrl = "https://facebook.com",
                TwitterUrl = "https://twitter.com",
                InstagramUrl = "https://instagram.com"
            },
            new()
            {
                FullName = "Aysel Məmmədova",
                Designation = "Lead UI/UX Designer",
                Bio = "Müasir istifadəçi təcrübəsi və dizayn sistemləri üzrə beynəlxalq mütəxəssis.",
                ImageUrl = "img/team-2.jpg",
                FacebookUrl = "https://facebook.com",
                TwitterUrl = "https://twitter.com",
                InstagramUrl = "https://instagram.com"
            },
            new()
            {
                FullName = "Rəşad Əliyev",
                Designation = "Full Stack Developer",
                Bio = "React, Next.js və Node.js üzrə peşəkar təlimçi.",
                ImageUrl = "img/team-3.jpg",
                FacebookUrl = "https://facebook.com",
                TwitterUrl = "https://twitter.com",
                InstagramUrl = "https://instagram.com"
            },
            new()
            {
                FullName = "Nərmin Qasımova",
                Designation = "Data Scientist & AI Specialist",
                Bio = "Süni intellekt və data analitikası sahəsində tədqiqatçı.",
                ImageUrl = "img/team-4.jpg",
                FacebookUrl = "https://facebook.com",
                TwitterUrl = "https://twitter.com",
                InstagramUrl = "https://instagram.com"
            }
        };
        await context.Instructors.AddRangeAsync(instructors);
        await context.SaveChangesAsync();
    }

    private static async Task SeedCoursesAsync(AppDbContext context)
    {
        if (await context.Courses.AnyAsync()) return;

        var webCat = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Veb Proqramlaşdırma");
        var designCat = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Qrafik və UI/UX Dizayn");

        var instructor1 = await context.Instructors.OrderBy(i => i.Id).FirstOrDefaultAsync();
        var instructor2 = await context.Instructors.OrderBy(i => i.Id).Skip(1).FirstOrDefaultAsync() ?? instructor1;

        if (webCat == null || instructor1 == null) return;

        var courses = new List<Course>
        {
            new()
            {
                Title = "C# və ASP.NET Core MVC Sıfırdan İrəliyə",
                Description = "Praktiki layihələr əsasında Clean Architecture, Identity və EF Core dərsləri.",
                Price = 149.00m,
                DurationHours = 48,
                ImageUrl = "img/course-1.jpg",
                CategoryId = webCat.Id,
                Instructors = [instructor1],
                IsPopular = true
            },
            new()
            {
                Title = "Müasir UI/UX Dizayn & Prototip Hazırlanması",
                Description = "Figma ilə sıfırdan dizayn sistemlərinin və mobil interfeyslərin qurulması.",
                Price = 119.00m,
                DurationHours = 36,
                ImageUrl = "img/course-2.jpg",
                CategoryId = designCat?.Id ?? webCat.Id,
                Instructors = [instructor2!],
                IsPopular = true
            },
            new()
            {
                Title = "Full-Stack Web İnkişafı: ASP.NET & React",
                Description = "RESTful API və React inteqrasiyası ilə real biznes tətbiqinin hazırlanması.",
                Price = 189.00m,
                DurationHours = 60,
                ImageUrl = "img/course-3.jpg",
                CategoryId = webCat.Id,
                Instructors = new[] { instructor1, instructor2! }.DistinctBy(i => i.Id).ToList(),
                IsPopular = true
            }
        };
        await context.Courses.AddRangeAsync(courses);
        await context.SaveChangesAsync();
    }

    private static readonly string[] DemoStudentEmails =
        ["leyla.kerimova@elearning.com", "eli.huseynov@elearning.com", "murad.rzayev@elearning.com", "nigar.aliyeva@elearning.com"];

    /// <summary>Demo requests the registered demo students sent to the admins; inserted only while no member has sent one.</summary>
    private static async Task SeedSupportRequestsAsync(AppDbContext context)
    {
        if (await context.ContactMessages.AnyAsync(m => m.UserId != null)) return;

        var students = await context.Users
            .Where(u => u.Email != null && DemoStudentEmails.Contains(u.Email))
            .OrderBy(u => u.Email)
            .ToListAsync();
        if (students.Count == 0) return;

        var presets = ElearningMvc.ViewModels.Accounts.SupportTopics.Presets;
        (string Subject, string Message, bool IsRead)[] requests =
        [
            (presets[0], "Video dərs açılmır: yükləmə dairəsi fırlanır və 5-ci dərsdə dayanır. Başqa brauzerdə də eyni problemdir.", true),
            (presets[1], "Kursun ödənişi üçün qaimə (invoys) lazımdır. Şirkət adına rəsmiləşdirmək mümkündürmü?", false),
            (presets[2], "Kursa yazıldıqdan sonra dərslər hansı tarixdə başlayır və qrupa necə qoşulacağam?", false),
            (presets[3], "Kursu bitirdikdən sonra sertifikatı haradan yükləyə bilərəm və üzərində adım necə yazılacaq?", true),
            (presets[4], "Profil şəklimi yükləyə bilmirəm: 5 MB-dan kiçik fayl da xəta verir. Kömək edə bilərsiniz?", false),
            (presets[5], "Video dərslərə sürət seçimi (1.5x) əlavə olunsa, çox rahat olardı.", true),
            ("Dərs konspektlərinin PDF versiyası", "Hər dərsin konspektini PDF formatında yükləmək mümkün olacaqmı? Oflayn öyrənmək istəyirəm.", false)
        ];

        for (var i = 0; i < requests.Length; i++)
        {
            var student = students[i % students.Count];
            context.ContactMessages.Add(new ContactMessage
            {
                Name = student.FullName,
                Email = student.Email ?? string.Empty,
                Subject = requests[i].Subject,
                Message = requests[i].Message,
                IsRead = requests[i].IsRead,
                UserId = student.Id,
                CreatedAt = DateTime.UtcNow.AddHours(-(requests.Length - i) * 9)
            });
        }

        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Only enrolled students may review a course, so the demo reviewers get an enrollment in each course
    /// they reviewed. Adds just the missing ones, which also repairs databases seeded before that rule.
    /// </summary>
    private static async Task SeedReviewerEnrollmentsAsync(AppDbContext context)
    {
        var missing = await context.CourseReviews
            .Where(r => r.AppUser!.Email != null && DemoStudentEmails.Contains(r.AppUser.Email)
                        && !context.Enrollments.Any(e => e.CourseId == r.CourseId && e.AppUserId == r.AppUserId))
            .Select(r => new { r.CourseId, r.AppUserId })
            .ToListAsync();
        if (missing.Count == 0) return;

        foreach (var m in missing)
        {
            context.Enrollments.Add(new Enrollment { CourseId = m.CourseId, AppUserId = m.AppUserId });
        }

        await context.SaveChangesAsync();

        foreach (var group in missing.GroupBy(m => m.CourseId))
        {
            var added = group.Count();
            await context.Courses
                .Where(c => c.Id == group.Key)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.StudentCount, c => c.StudentCount + added));
        }
    }

    /// <summary>Approved demo reviews written by the demo students; inserted only while there are no reviews at all.</summary>
    private static async Task SeedReviewsAsync(AppDbContext context)
    {
        if (await context.CourseReviews.AnyAsync()) return;

        var courses = await context.Courses.OrderBy(c => c.Id).Take(3).ToListAsync();
        var students = await context.Users.Where(u => u.Email != null && DemoStudentEmails.Contains(u.Email)).OrderBy(u => u.Email).ToListAsync();
        if (courses.Count == 0 || students.Count == 0) return;

        (int Rating, string Comment)[] samples =
        [
            (5, "Dərslər çox aydın və praktikdir. Real layihə nümunələri çox kömək oldu."),
            (4, "Müəllim suallara tez cavab verir, materiallar keyfiyyətlidir."),
            (5, "Kursdan sonra işdə təklif aldım. Hamıya tövsiyə edirəm!"),
            (4, "Məzmun zəngindir, bir az daha çox tapşırıq olsaydı mükəmməl olardı.")
        ];

        for (var i = 0; i < courses.Count; i++)
        {
            for (var j = 0; j < students.Count; j++)
            {
                var sample = samples[(i + j) % samples.Length];
                context.CourseReviews.Add(new CourseReview
                {
                    CourseId = courses[i].Id,
                    AppUserId = students[j].Id,
                    Rating = sample.Rating,
                    Comment = sample.Comment,
                    IsApproved = true,
                    SubmittedAt = DateTime.UtcNow.AddDays(-(i * 4 + j + 1))
                });
            }
        }

        await context.SaveChangesAsync();

        foreach (var course in courses)
        {
            await ElearningMvc.Services.ReviewAggregates.RecalculateAsync(context, course.Id);
        }
    }

    private static async Task SeedTestimonialsAsync(AppDbContext context)
    {
        if (await context.Testimonials.AnyAsync()) return;

        var testimonials = new List<Testimonial>
        {
            new()
            {
                ClientName = "Leyla Kərimova",
                Profession = "UI/UX Dizayner",
                Comment = "Praktiki tapşırıqlar və rəylər inanılmaz dərəcədə faydalı oldu. Hamıya tövsiyə edirəm!",
                ImageUrl = "img/testimonial-1.jpg"
            },
            new()
            {
                ClientName = "Əli Hüseynov",
                Profession = "Junior Software Developer",
                Comment = "Bu platformadakı dərslər sayəsində ilk proqramçı işimi tapdım! Müəllimlər hər detalı incəliyinə qədər izah edirlər.",
                ImageUrl = "img/testimonial-2.jpg"
            },
            new()
            {
                ClientName = "Murad Rzayev",
                Profession = "Frontend Mühəndisi",
                Comment = "Layihələrin strukturu və Clean Code yanaşması tədrisin ən güclü cəhətidir.",
                ImageUrl = "img/testimonial-3.jpg"
            },
            new()
            {
                ClientName = "Nigar Əliyeva",
                Profession = "Rəqəmsal Marketinq Mütəxəssisi",
                Comment = "SEO və sosial şəbəkə kurslarından sonra ilk müştərilərimi qazandım. Dərslər real nümunələrlə zəngindir.",
                ImageUrl = "img/testimonial-4.jpg"
            }
        };
        await context.Testimonials.AddRangeAsync(testimonials);
        await context.SaveChangesAsync();
    }

    private static async Task SeedSiteSettingsAsync(AppDbContext context)
    {
        if (await context.SiteSettings.AnyAsync()) return;

        context.SiteSettings.Add(new SiteSetting());
        await context.SaveChangesAsync();
    }

    private static async Task SeedSliderAsync(AppDbContext context)
    {
        if (await context.SliderItems.AnyAsync()) return;

        var sliders = new List<SliderItem>
        {
            new()
            {
                Subtitle = "Ən Yaxşı Onlayn Kurslar",
                Title = "Evinizdən Çıxmadan Təhsil Alın",
                Text = "Peşəkar müəllimlər tərəfindən hazırlanmış ən müasir texnologiya, proqramlaşdırma və dizayn kurslarına qoşulun.",
                ImageUrl = "img/carousel-1.jpg",
                PrimaryButtonText = "Kurslara Bax",
                PrimaryButtonUrl = "/Courses",
                SecondaryButtonText = "İndi Başla",
                SecondaryButtonUrl = "/Account/Register",
                SecondaryButtonGuestsOnly = true,
                DisplayOrder = 1,
                IsActive = true
            },
            new()
            {
                Subtitle = "Karyeranıza Yeni Başlanğıc",
                Title = "Gələcəyin Peşələrinə Yiyələnin",
                Text = "Praktiki dərslər, real layihələr və mentor dəstəyi ilə biliklərinizi zənginləşdirin.",
                ImageUrl = "img/carousel-2.jpg",
                PrimaryButtonText = "Haqqımızda",
                PrimaryButtonUrl = "/Home/About",
                SecondaryButtonText = "Əlaqə",
                SecondaryButtonUrl = "/Home/Contact",
                SecondaryButtonGuestsOnly = false,
                DisplayOrder = 2,
                IsActive = true
            }
        };
        await context.SliderItems.AddRangeAsync(sliders);
        await context.SaveChangesAsync();
    }

    private static async Task SeedFeatureCardsAsync(AppDbContext context)
    {
        if (await context.FeatureCards.AnyAsync()) return;

        // The icon library itself is created by a migration; cards pick from it.
        var icons = await context.FeatureIcons.ToDictionaryAsync(i => i.ImageUrl, i => (int?)i.Id);
        int? Icon(string file) => icons.GetValueOrDefault($"img/icons/{file}.svg");

        var features = new List<FeatureCard>
        {
            new()
            {
                FeatureIconId = Icon("graduation-cap"),
                Title = "Təcrübəli Müəllimlər",
                Text = "Öz sahəsində illərin təcrübəsinə malik beynəlxalq səviyyəli mütəxəssislər.",
                DisplayOrder = 1,
                IsActive = true
            },
            new()
            {
                FeatureIconId = Icon("globe"),
                Title = "Onlayn Dərslər",
                Text = "İstənilən vaxt və məkandan rahat qoşulma imkanı və video arxiv.",
                DisplayOrder = 2,
                IsActive = true
            },
            new()
            {
                FeatureIconId = Icon("home"),
                Title = "Ev Tapşırıqları",
                Text = "Hər dərsin sonunda praktiki tapşırıqlar və müəllim rəyi.",
                DisplayOrder = 3,
                IsActive = true
            },
            new()
            {
                FeatureIconId = Icon("book-open"),
                Title = "Geniş Kitabxana",
                Text = "Zəngin dərs materialları, mənbə kodları və elektron vəsaitlər.",
                DisplayOrder = 4,
                IsActive = true
            }
        };
        await context.FeatureCards.AddRangeAsync(features);
        await context.SaveChangesAsync();
    }
}
