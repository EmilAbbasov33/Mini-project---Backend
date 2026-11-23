# Admin Məzmun İdarəetməsi — İcra Planı

> **İcraçı üçün:** `anthropic-skills:executing-plans` skill-i ilə tapşırıq-tapşırıq icra et. Addımlar `- [ ]` checkbox-dur.

**Məqsəd:** Ana səhifə, kurs səhifələri və footer-də hazırda kodda sabit olan məzmunu admin paneldən idarə olunan etmək; sayt ilk açılışda **indiki ilə piksel-piksel eyni** görünməlidir.

**Arxitektura:** Mövcud qat strukturu saxlanılır: Controller → `Services/Interfaces` → `Services/Implementations` → `AppDbContext` → `Models/Entities`. Yeni məzmun 3 yeni cədvəldə (`SliderItems`, `FeatureCards`, `SiteSettings` — sonuncu tək sətirlik) və mövcud `Courses`/`Instructors` cədvəllərinə əlavə sütunlarda saxlanılır. Yeni sətirlər `DbSeeder`-də **indiki sabit mətnlərlə** doldurulur. Formlar `Models/InputModels` + `InputModelMappings.cs`, şəkillər `FileService` + `ImageReplacement` ilə.

**Texnologiya:** .NET 10, ASP.NET Core MVC, EF Core + SQL Server LocalDB, Identity, Bootstrap 5 + Font Awesome 5 (mövcud tema).

**Spec:** Bu sənədin "Əhatə" bölməsi + istifadəçi ilə 2026-11-23 audit cədvəli.

## Əhatə (istifadəçinin seçdiyi 16 maddə)

| # | Maddə | Tapşırıq |
|---|---|---|
| 1 | Slider (2 slayd) | T8 |
| 2 | Üstünlüklər (4 kart) | T9 |
| 3 | Haqqımızda bloku | T7 |
| 4–5 | Ulduzlar (ana səhifə, kurslar, detal) | T2 |
| 6 | Təlimçi göstər/gizlət | T5 |
| 7 | Testimonial Rating (istifadəsiz — silinir) | T1 |
| 8 | Deaktiv kateqoriyanın kursları | T4 |
| 9 | Kursu gizlətmək | T3 + T4 |
| 10–12 | "Tam kurs və ömürlük giriş", Sertifikat, Format | T3 |
| 13 | Ünvan, telefon, email | T6 |
| 14 | Footer sosial linkləri | T6 |
| 15 | Copyright | T6 |
| 16 | "Yeniliklər" mətni | T6 |

**Əhatədən kənar (bilərəkdən):** sayt adı "eLEARNING" (navbar/başlıq), kateqoriya ikonu və sırası, tələbə sayının idarəsi, təlimçi boş sosial linkləri, footer "Qalereya", bölmə başlıqları ("Kurs Kateqoriyaları" və s.).

## Global Məhdudiyyətlər

- Public saytın dizaynı dəyişmir: eyni HTML strukturu, eyni CSS sinifləri. Seed-dən sonra hər səhifə əvvəlki ilə eyni görünməlidir.
- Hər sxem dəyişikliyi = ayrıca EF miqrasiyası (`dotnet ef migrations add <Ad>`). Bazaya tətbiq yalnız istifadəçinin icazəsi ilə.
- `dotnet build` — 0 warning / 0 error (TreatWarningsAsErrors).
- Flat layout saxlanılır; `src/` və `tests/` qovluğu yaradılmır. Layihədə test proyekti yoxdur → yoxlama = build + brauzerdə əl ilə/vizual müqayisə.
- Commit: ingiliscə, What/How gövdəsi, AI attribution sətri YOX, author `271993693+EmilAbbasov33@users.noreply.github.com`. Hər tapşırıq = 1 commit. Push yalnız istifadəçi icazəsi ilə.
- Yeni admin bölmələri `[Authorize(Policy = ...)]` ilə qorunur; yeni icazələr `Permissions.GetAllPermissions()` və `GetGroupedPermissions()`-a əlavə olunur (SuperAdmin seed zamanı avtomatik alır).
- Admin mətnləri Azərbaycanca, mövcud admin formlarının üslubunda (`card`, `form-label fw-bold`, `rounded-pill`).
- Seed idempotentdir: `if (!await context.X.AnyAsync())` nümunəsi.

## Review Focus

1. **Gizli kursa birbaşa link:** `/Courses/Details/{id}` gizli kurs və ya deaktiv kateqoriyanın kursu üçün **404** qaytarmalı, `Enroll` POST isə rədd etməlidir (T4).
2. **SiteSettings sətri yoxdur** (təzə baza, seed hələ işləməyib): footer çökməməli, indiki mətnləri göstərməlidir. Entity default dəyərləri = indiki mətnlər (T6).
3. **Təhlükəli link:** slider düymə URL-i `javascript:alert(1)` → validasiya xətası. Yalnız `/` ilə başlayan və ya `http(s)://` qəbul olunur (T8, T6 sosial linklər).
4. **Ayar dəyişikliyi dərhal görünür:** settings save-dən sonra keş təmizlənir və footer yenilənir (T6).
5. **Reytinq 4.5 → 4 dolu + 1 yarım ulduz; 5.0 → 5 dolu** (indiki ilə eyni) (T2).

## Skill-lər (icra zamanı)

| Skill | Harada |
|---|---|
| `writing-plans` | Bu plan |
| `executing-plans` | Bütün icra |
| `built-in-browser` | T0 baseline ekran görüntüləri, hər public dəyişiklikdən sonra müqayisə |
| `optimizing-ef-core-queries` | T4 (görünürlük filtrləri), T6 (settings keşi) |
| `verification-before-completion` | Hər tapşırığın sonunda |
| `requesting-code-review` | T10 |
| `finishing-a-development-branch` | T10 (push/merge qərarı) |

## Fayl Xəritəsi

**Yeni:**
- `Models/Entities/SliderItem.cs`, `FeatureCard.cs`, `SiteSetting.cs`
- `Models/InputModels/SliderItemInputModel.cs`, `FeatureCardInputModel.cs`, `SiteSettingInputModel.cs`
- `Common/Validation/SafeUrlAttribute.cs` — yalnız `/...` və `http(s)://`
- `Services/Interfaces/ISliderService.cs`, `IFeatureCardService.cs`, `ISiteSettingsService.cs` + `Implementations/` qarşılıqları
- `Areas/Admin/Controllers/SliderController.cs`, `FeaturesController.cs`, `SettingsController.cs` + `Areas/Admin/Views/{Slider,Features}/{Index,Create,Edit}.cshtml`, `Areas/Admin/Views/Settings/Edit.cshtml`
- `Views/Shared/_RatingStars.cshtml`

**Dəyişən:** `Course.cs`, `Instructor.cs`, `Testimonial.cs`, `CatalogConfigurations.cs` (+ yeni konfiqurasiyalar), `AppDbContext.cs`, `DbSeeder.cs`, `InputModelMappings.cs`, `Security/Permissions.cs`, `ServiceCollectionExtensions.cs`, `CourseService.cs`, `CategoryService.cs`, `InstructorService.cs`, `EnrollmentService.cs`, `HomeController.cs`, `CoursesController.cs`, `HomeIndexViewModel.cs`, `_AdminLayout.cshtml`, admin Courses/Instructors/Testimonials view-ları, public `Home/Index`, `Courses/Index`, `Courses/Details`, `Shared/_Footer`.

---

### Task 0: Baseline və branch

- [ ] Branch: `git switch -c feature/admin-content` (`refactor/pro-audit`-dən).
- [ ] Saytı işə sal (`dotnet run`), built-in browser ilə **tam səhifə** ekran görüntüləri: `/`, `/Courses`, `/Courses/Details/1` (footer daxil). `docs/plans/baseline/` altında saxla — commit olunmur (`.gitignore`-a `docs/plans/baseline/`).
- [ ] Gözlənilən: 3 PNG fayl. Bunlar T10-da "eyni görünür" yoxlamasının etalonudur.

### Task 1: Testimonial Rating-in silinməsi

**Files:** `Testimonial.cs`, `TestimonialInputModel.cs`, `InputModelMappings.cs:83,92`, `Areas/Admin/Views/Testimonials/{Index:50,Create:33-35,Edit:36-38}.cshtml`, `DbSeeder.cs` (testimonial seed-də `Rating =` varsa), miqrasiya.

- [ ] `Rating` xassəsini entity, input model və mapping-dən sil; admin formlardakı sahəni və siyahıdakı ulduz sütununu sil (başlıq `<th>` + `colspan` düzəlişi).
- [ ] `dotnet build` → 0/0.
- [ ] `dotnet ef migrations add RemoveTestimonialRating` → `Up` yalnız `DropColumn("Rating", "Testimonials")` olmalıdır.
- [ ] Commit: `Remove unused Rating from testimonials`.

### Task 2: Reytinqə uyğun ulduzlar

**Files:** Create `Views/Shared/_RatingStars.cshtml` (`@model RatingStarsModel`); Modify `Views/Home/Index.cshtml:178-182`, `Views/Courses/Index.cshtml:84-88`, `Views/Courses/Details.cshtml:39-43`.

- [ ] Partial: `full = (int)Math.Floor(r)`, `half = r - full >= 0.5`, `empty = 5 - full - (half?1:0)`. Siniflər: dolu `fa fa-star`, yarım `fa fa-star-half-alt`, boş `far fa-star`. Element tipi və əlavə siniflər parametrlə gəlir, çünki ana səhifə/siyahıda `<small class="fa fa-star text-warning">`, detalda `<i class="fa fa-star">` istifadə olunur → partial modeli: `RatingStarsModel(double Rating, string Tag, string ExtraCss)` (record, `Models/ViewModels/CatalogListItems.cs`-ə).
- [ ] Əvvəl yoxla: `_Layout.cshtml`-dəki Font Awesome versiyası `far` (regular) və `fa-star-half-alt`-ı dəstəkləyir.
- [ ] 3 view-da 5 sabit ulduzu partial çağırışı ilə əvəz et.
- [ ] Yoxlama: build 0/0; brauzerdə reytinq 5.0 olan kurs — 5 dolu (baseline ilə eyni); admin-də bir kursu 3.5 et → 3 dolu + 1 yarım + 1 boş; sonra 5.0-a qaytar.
- [ ] Commit: `Render course rating stars from the actual rating`.

### Task 3: Kursun yeni sahələri

**Files:** `Course.cs`, `CatalogConfigurations.cs` (CourseConfiguration), `CourseInputModel.cs`, `InputModelMappings.cs` (Course ToInputModel/ApplyTo), `Areas/Admin/Views/Courses/{Create,Edit,Index}.cshtml`, `Views/Courses/Details.cshtml:77,95,99`, miqrasiya.

**Interfaces — Produces:** `Course.IsPublished` (bool), `Course.HasCertificate` (bool), `Course.Format` (string), `Course.AccessText` (string) — T4 bunlardan istifadə edir.

- [ ] Entity: `bool IsPublished = true`, `bool HasCertificate = true`, `string Format = "Onlayn"`, `string AccessText = "Tam kurs və ömürlük giriş"`.
- [ ] Config: `Format` max 50, `AccessText` max 200; hər 4 sütun üçün `HasDefaultValue(...)` eyni dəyərlərlə → mövcud kurslar indiki mətnləri alır.
- [ ] Input model: `[Required, StringLength(50)] Format`, `[Required, StringLength(200)] AccessText`, `HasCertificate`, `IsPublished`; mapping hər iki istiqamətdə.
- [ ] Admin Create/Edit: "Format", "Giriş mətni" input-ları; "Sertifikat verilir" və "Saytda göstərilsin" checkbox-ları (`IsPopular` checkbox-u nümunəsi ilə). Admin Index: gizli kurs üçün `badge bg-secondary` "Gizli".
- [ ] Details view: `Tam kurs və ömürlük giriş` → `@Model.Course.AccessText`; `Bəli` → `HasCertificate ? "Bəli" : "Xeyr"` (`text-success` yalnız "Bəli"-də); `Onlayn` → `@Model.Course.Format`.
- [ ] `dotnet ef migrations add AddCourseDisplayFields` → 4 `AddColumn`, hamısında `defaultValue` var.
- [ ] Yoxlama: build 0/0; miqrasiya tətbiqindən sonra (icazə ilə) detal səhifəsi baseline ilə eyni; admin-də Format="Hibrid" → saytda "Hibrid".
- [ ] Commit: `Make course access text, certificate, format and visibility editable`.

### Task 4: Görünürlük qaydaları (gizli kurs + deaktiv kateqoriya)

**Files:** `CourseService.cs`, `ICourseService.cs`, `CategoryService.cs`, `EnrollmentService.cs`, `Controllers/CoursesController.cs`, admin `CoursesController.cs` (yalnız çağırış adları dəyişərsə).

**Interfaces — Produces:** `ICourseService.GetPublishedCourseByIdAsync(int id, CancellationToken ct) : Task<Course?>`; `GetCoursesPageAsync(..., bool publishedOnly = false, ...)`.

- [ ] `CourseService`-də private `IQueryable<Course> Published(IQueryable<Course> q) => q.Where(c => c.IsPublished && c.Category!.IsActive)`.
- [ ] Tətbiq: `GetPopularCoursesAsync`, `GetRelatedCoursesAsync`, `GetCoursesPageAsync` (yalnız `publishedOnly: true` olanda — public controller ötürür; admin bütün kursları görür), yeni `GetPublishedCourseByIdAsync`. Admin edit `GetCourseByIdAsync` dəyişmir.
- [ ] Public `CoursesController.Details` → `GetPublishedCourseByIdAsync`, null → `NotFound()`.
- [ ] `EnrollmentService.EnrollUserAsync`: kurs gizlidirsə və ya kateqoriyası deaktivdirsə `OperationResult.Failure("Bu kurs hazırda qeydiyyat üçün açıq deyil.")`.
- [ ] `CategoryService.GetAllCategoriesAsync`: `activeOnly == true` olanda `CourseCount` = yalnız `IsPublished` kurslar (ana səhifədə "N Kurs" gizli kursu saymasın).
- [ ] `optimizing-ef-core-queries` ilə yoxla: filtr SQL-ə düşür (client evaluation yoxdur), N+1 yoxdur.
- [ ] Yoxlama (brauzer): kursu gizlət → ana səhifə/siyahı/oxşar kurslardan itir, detal linki 404; kateqoriyanı deaktiv et → onun kursları hər yerdən itir; geri qaytar → baseline ilə eyni.
- [ ] Commit: `Hide unpublished courses and courses of inactive categories`.

### Task 5: Təlimçi "Ana səhifədə göstər"

**Files:** `Instructor.cs`, config, `InstructorInputModel.cs`, mapping, `InstructorService.cs` + interface, `HomeController.cs:25`, admin `Instructors/{Create,Edit,Index}.cshtml`, miqrasiya.

- [ ] `bool ShowOnHomePage = true`, config `HasDefaultValue(true)`.
- [ ] `IInstructorService.GetHomePageInstructorsAsync(CancellationToken ct) : Task<IReadOnlyList<Instructor>>` — `Where(i => i.ShowOnHomePage)`, sıra `FullName`. `HomeController.Index` bunu çağırır. About/Team səhifələri dəyişmir (bütün təlimçilər).
- [ ] Admin: checkbox "Ana səhifədə göstərilsin"; siyahıda badge.
- [ ] `dotnet ef migrations add AddInstructorShowOnHomePage`.
- [ ] Yoxlama: söndür → ana səhifədən itir, `/Team`-də qalır.
- [ ] Commit: `Let admins choose which instructors appear on the home page`.

### Task 6: Sayt ayarları (footer)

**Files:** Create `SiteSetting.cs`, `SiteSettingInputModel.cs`, `SafeUrlAttribute.cs`, `ISiteSettingsService.cs`, `SiteSettingsService.cs`, `Areas/Admin/Controllers/SettingsController.cs`, `Areas/Admin/Views/Settings/Edit.cshtml`; Modify `AppDbContext.cs`, config, `Permissions.cs`, `ServiceCollectionExtensions.cs` (`AddMemoryCache` yoxdursa + DI), `DbSeeder.cs`, `_AdminLayout.cshtml`, `Views/Shared/_Footer.cshtml:15-22,50,62`.

**Interfaces — Produces:**
- `ISiteSettingsService.GetAsync(CancellationToken ct = default) : Task<SiteSetting>` — heç vaxt null deyil (sətir yoxdursa `new SiteSetting()` = default mətnlər); `IMemoryCache`, açar `"site-settings"`.
- `ISiteSettingsService.UpdateAsync(SiteSettingInputModel model, CancellationToken ct) : Task<OperationResult>` — save + keşi sil.
- `Permissions.Settings.Manage = "Permissions.Settings.Manage"`, qrup `"Sayt ayarları"`.

- [ ] Entity (default dəyərlər = indiki footer mətnləri, hərfi-hərfinə):
  `Address = "Bakı şəhəri, Azərbaycan"`, `Phone = "+994 12 345 67 89"`, `Email = "info@elearning.az"`, `TwitterUrl/FacebookUrl/YoutubeUrl/LinkedinUrl = "#"`, `CopyrightHolder = "eLEARNING"`, `CopyrightText = "Bütün hüquqlar qorunur."`, `NewsletterText = "Yeni kurslar və endirimlərdən ilk siz xəbərdar olun."` + T7-nin About sahələri (eyni miqrasiyada).
- [ ] `SafeUrlAttribute`: boş, `#`, `/`-lə başlayan (amma `//` yox), və ya `Uri` sxemi `http`/`https` → valid; qalan hər şey xəta "Link `/` və ya `https://` ilə başlamalıdır."
- [ ] Footer: `@inject ISiteSettingsService SiteSettings` + `var s = await SiteSettings.GetAsync();` → mətnləri əvəz et. Sosial düymə yalnız URL boş deyilsə render olunur. Copyright sətri: `&copy; <a class="border-bottom" href="#">@s.CopyrightHolder</a>, @s.CopyrightText`.
- [ ] Admin: `SettingsController` (GET/POST `Edit`, `[Authorize(Policy = Permissions.Settings.Manage)]`), tək forma; sidebar-a "Sayt ayarları" linki.
- [ ] Seed: `if (!await context.SiteSettings.AnyAsync()) context.SiteSettings.Add(new SiteSetting());`
- [ ] `dotnet ef migrations add AddSiteSettings` → yeni cədvəl.
- [ ] Yoxlama: footer baseline ilə eyni; telefonu dəyiş → save-dən sonra dərhal footer-də yeni nömrə; Twitter linkini boşalt → düymə itir; `javascript:x` → validasiya xətası.
- [ ] Commit: `Move footer contact, social, copyright and newsletter texts to site settings`.

### Task 7: Haqqımızda bloku (ana səhifə)

**Files:** `SiteSetting.cs` (T6-da sütunlar artıq əlavə olunub), `SiteSettingInputModel.cs`, `SiteSettingsService.cs`, `Areas/Admin/Views/Settings/Edit.cshtml`, `Views/Home/Index.cshtml:99-119`.

**Interfaces — Consumes:** T6-nın `ISiteSettingsService`. **Produces:** `SiteSetting.AboutPointList : IReadOnlyList<string>` (`[NotMapped]`, `AboutPoints`-u sətirlərə bölür, boş sətirləri atır).

- [ ] Sahələr (T6 miqrasiyasına daxil): `AboutTitle = "eLEARNING Platformasına Xoş Gəlmisiniz"`, `AboutText = "Biz sizə ən qabaqcıl ... təmin etməkdir."` (Index.cshtml:105-dən hərfi-hərfinə), `AboutImageUrl = "img/about.jpg"`, `AboutPoints = "Peşəkar Təlimçilər\nDaimi Dəstək və Mentorluq\nSertifikat Təminatı\nReal Layihələr Üzərində Təcrübə"`.
- [ ] Admin formada "Haqqımızda bloku" bölməsi: başlıq, mətn (textarea), bəndlər (textarea, "hər sətir bir bənd"), şəkil yükləmə (`ImageReplacement`, qovluq `"about"`; `img/about.jpg` template faylı silinmir — `FileService` yalnız `uploads/`-u silir).
- [ ] Home view: `@inject ISiteSettingsService` (və ya `HomeIndexViewModel.Settings` — controller-də bir dəfə yüklə; **seçim: ViewModel**, view-da inject yalnız footer üçün).
- [ ] Yoxlama: ana səhifə baseline ilə eyni; bənd əlavə et → 5-ci bənd görünür.
- [ ] Commit: `Make the home page About block editable`.

### Task 8: Slider

**Files:** Create `SliderItem.cs`, `SliderItemInputModel.cs`, `ISliderService.cs`, `SliderService.cs`, `Areas/Admin/Controllers/SliderController.cs`, `Areas/Admin/Views/Slider/{Index,Create,Edit}.cshtml`; Modify `AppDbContext`, config, `Permissions.cs`, DI, `DbSeeder.cs`, `HomeIndexViewModel.cs`, `HomeController.cs`, `Views/Home/Index.cshtml:6-46`, `_AdminLayout.cshtml`.

**Interfaces — Produces:**
- `ISliderService.GetActiveAsync(ct) : Task<IReadOnlyList<SliderItem>>` (`IsActive`, `OrderBy(DisplayOrder).ThenBy(Id)`), `GetAllAsync`, `GetByIdAsync`, `CreateAsync/UpdateAsync(SliderItemInputModel)`, `DeleteAsync(int)` → `OperationResult` (mövcud servis nümunəsi).
- `Permissions.Content.Manage = "Permissions.Content.Manage"`, qrup `"Ana səhifə məzmunu"` (T9 da istifadə edir).

- [ ] Entity: `Subtitle` (h5, max 100), `Title` (h1, max 200), `Text` (max 500), `ImageUrl`, `PrimaryButtonText`/`PrimaryButtonUrl`, `SecondaryButtonText?`/`SecondaryButtonUrl?`, `SecondaryButtonGuestsOnly` (bool), `DisplayOrder` (int), `IsActive`.
- [ ] Input: URL-lərdə `[SafeUrl]`; şəkil create-də məcburi, `[AllowedImage]`.
- [ ] Seed (Index.cshtml-dən hərfi-hərfinə):
  1. `carousel-1.jpg`, "Ən Yaxşı Onlayn Kurslar" / "Evinizdən Çıxmadan Təhsil Alın" / mətn 17-ci sətir; "Kurslara Bax" → `/Courses`; "İndi Başla" → `/Account/Register`, `GuestsOnly = true`; order 1.
  2. `carousel-2.jpg`, "Karyeranıza Yeni Başlanğıc" / "Gələcəyin Peşələrinə Yiyələnin" / mətn 36; "Haqqımızda" → `/Home/About`; "Əlaqə" → `/Home/Contact`; order 2.
- [ ] View: `@foreach` eyni markup; `alt="Carousel @(i+1)"`; ikinci düymə `SecondaryButtonText` boşdursa və ya `GuestsOnly && authenticated` olduqda render olunmur. Aktiv slayd yoxdursa bütün carousel bloku render olunmur.
- [ ] `dotnet ef migrations add AddSliderItems`.
- [ ] Yoxlama: ana səhifə baseline ilə eyni (giriş etmiş və etməmiş halda); 3-cü slayd əlavə et → carousel-də görünür; deaktiv et → itir.
- [ ] Commit: `Manage home page slider from the admin panel`.

### Task 9: Üstünlük kartları

**Files:** Create `FeatureCard.cs`, `FeatureCardInputModel.cs`, `IFeatureCardService.cs`, `FeatureCardService.cs`, `Areas/Admin/Controllers/FeaturesController.cs`, `Areas/Admin/Views/Features/{Index,Create,Edit}.cshtml`; Modify `AppDbContext`, config, DI, `DbSeeder.cs`, `HomeIndexViewModel.cs`, `HomeController.cs`, `Views/Home/Index.cshtml:48-91`, `_AdminLayout.cshtml`.

**Interfaces — Consumes:** `Permissions.Content.Manage` (T8). **Produces:** `IFeatureCardService` — T8 ilə eyni metod dəsti.

- [ ] Entity: `IconClass` (max 50, regex `^[a-z0-9 -]+$`, məs. `fa-graduation-cap`), `Title` (max 100), `Text` (max 300), `DisplayOrder`, `IsActive`.
- [ ] Seed (4 kart, Index.cshtml:55-84-dən hərfi-hərfinə): `fa-graduation-cap` "Təcrübəli Müəllimlər"; `fa-globe` "Onlayn Dərslər"; `fa-home` "Ev Tapşırıqları"; `fa-book-open` "Geniş Kitabxana"; order 1–4.
- [ ] View: `<i class="fa fa-3x @card.IconClass text-primary mb-4">`; `data-wow-delay` = `0.1 + 0.2*i` → "0.1s/0.3s/0.5s/0.7s" (`InvariantCulture`, nöqtə ilə!).
- [ ] Admin formada ikon sahəsinin yanında canlı önizləmə (`<i>` + kiçik JS) və fontawesome.com/icons linki.
- [ ] `dotnet ef migrations add AddFeatureCards`.
- [ ] Yoxlama: baseline ilə eyni; `data-wow-delay` dəyərləri HTML mənbəyində nöqtə ilədir (vergül yox).
- [ ] Commit: `Manage home page feature cards from the admin panel`.

### Task 10: Yekun yoxlama, review, paylaşım

- [ ] `dotnet build` → 0/0; `dotnet ef migrations list` → 7 yeni miqrasiya ardıcıl.
- [ ] Təzə LocalDB bazası ilə (`ConnectionStrings` müvəqqəti fərqli DB adı) tətbiq → seed işləyir, sayt açılır (Review Focus #2).
- [ ] Built-in browser: `/`, `/Courses`, `/Courses/Details/1` tam səhifə ekran görüntüləri → T0 baseline ilə müqayisə; fərq olmamalıdır.
- [ ] Admin: hər yeni bölməni SuperAdmin ilə aç; `Permissions` səhifəsində yeni qruplar görünür; yetkisiz rol yeni bölmələri sidebar-da görmür və URL ilə 403 alır.
- [ ] `requesting-code-review` → tapıntıları düzəlt.
- [ ] `graphify update .`
- [ ] `finishing-a-development-branch`: push və `main`-ə birləşdirmə — **istifadəçinin icazəsi ilə**.

## İcra sırası və risk

T1 → T2 → T3 → T4 → T5 kiçik, müstəqildir. T6 → T7 eyni entity. T8 → T9 eyni icazə. Hər tapşırıq ayrıca commit olduğundan hər hansı biri geri qaytarıla bilər. Ən riskli yer **T8** (carousel JS markup-a həssasdır) — baseline müqayisəsi məhz bunun üçündür.
