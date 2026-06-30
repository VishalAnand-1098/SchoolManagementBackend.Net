using Microsoft.EntityFrameworkCore;
using SchoolManagement.Data.Context;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Data;

public static class CmsSeeder
{
    public static async Task SeedCmsAsync(ApplicationDbContext context)
    {
        if (await context.CmsPages.AnyAsync())
            return;

        var pages = new List<CmsPage>
        {
            Page("home", "Home", MenuGroup.None, 0, "<p>Welcome to Open Schooling Management System.</p>", "Open schooling for every learner."),
            Page("about-us", "About Us", MenuGroup.TopLevel, 1, "<h2>About Us</h2><p>We provide quality open schooling programmes aligned with national standards.</p>"),
            Page("courses", "Courses", MenuGroup.TopLevel, 2, "<h2>Courses</h2><p>Explore secondary and senior secondary courses.</p>"),
            Page("affiliation", "Affiliation", MenuGroup.TopLevel, 3, "<h2>Affiliation</h2><p>Learn about affiliation process and benefits.</p>"),
            Page("contact-us", "Contact Us", MenuGroup.None, 99, "<h2>Contact Us</h2><p>Reach out to our support team.</p>"),

            Page("programmes/secondary-level", "Secondary Level Programme", MenuGroup.Programmes, 1, "<h2>Secondary Level Programme</h2><p>Class 10 equivalent open schooling programme.</p>"),
            Page("programmes/senior-secondary-level", "Sr-Secondary Level Programme", MenuGroup.Programmes, 2, "<h2>Sr-Secondary Level Programme</h2><p>Class 12 Science, Commerce and Arts streams.</p>"),
            Page("programmes/counseling", "Counseling", MenuGroup.Programmes, 3, "<h2>Counseling</h2><p>Academic and career counseling services.</p>"),
            Page("programmes/admission", "Admission", MenuGroup.Programmes, 4, "<h2>Admission</h2><p>Admission guidelines and eligibility criteria.</p>"),
            Page("programmes/scheme-of-examination", "Scheme of Examination", MenuGroup.Programmes, 5, "<h2>Scheme of Examination</h2><p>Examination pattern and schedule.</p>"),
            Page("programmes/transfer-of-credit", "Transfer of Credit", MenuGroup.Programmes, 6, "<h2>Transfer of Credit</h2><p>Credit transfer policy and procedure.</p>"),
            Page("programmes/certification-criteria", "Certification Criteria", MenuGroup.Programmes, 7, "<h2>Certification Criteria</h2><p>Requirements for certification.</p>"),

            Page("accredited/find-institution", "Find Accredited Institution", MenuGroup.AccreditedInstitution, 1, "<h2>Find Accredited Institution</h2><p>Search accredited schools and study centers.</p>"),
            Page("accredited/partners-programme", "Partners Programme", MenuGroup.AccreditedInstitution, 2, "<h2>Partners Programme</h2><p>Partnership opportunities.</p>"),
            Page("accredited/online-accreditation-form", "Online Accreditation Form", MenuGroup.AccreditedInstitution, 3, "<h2>Online Accreditation Form</h2><p>Submit online accreditation application.</p>"),
            Page("accredited/school-accreditation-form", "School Accreditation Form", MenuGroup.AccreditedInstitution, 4, "<h2>School Accreditation Form</h2><p>Download and submit school accreditation form.</p>"),

            Page("downloads", "Download", MenuGroup.Download, 1, "<h2>Downloads</h2><p>Forms, circulars and resources.</p>"),
            Page("downloads/admit-card", "Admit Card", MenuGroup.Download, 2, "<h2>Admit Card</h2><p>Download your admit card using enrollment number.</p>"),
            Page("downloads/result", "Result", MenuGroup.Download, 3, "<h2>Result</h2><p>Check examination results online.</p>"),

            Page("quick-links/guidelines-student", "Gen. Guidelines (Student)", MenuGroup.QuickLinks, 1, "<h2>General Guidelines for Students</h2><p>Important guidelines for enrolled students.</p>"),
            Page("quick-links/guidelines-school", "Gen. Guidelines (School / Center)", MenuGroup.QuickLinks, 2, "<h2>General Guidelines for Schools</h2><p>Guidelines for affiliated schools and centers.</p>"),
            Page("quick-links/public-notice", "Public Notice", MenuGroup.QuickLinks, 3, "<h2>Public Notice</h2><p>Official public notices.</p>"),
            Page("quick-links/notice-board", "Notice Board", MenuGroup.QuickLinks, 5, "<h2>Notice Board</h2><p>Latest announcements.</p>"),
            Page("quick-links/news-events", "News & Events", MenuGroup.QuickLinks, 6, "<h2>News & Events</h2><p>Latest news and upcoming events.</p>")
        };

        await context.CmsPages.AddRangeAsync(pages);

        await context.CmsSliders.AddRangeAsync(new CmsSlider
        {
            Title = "Open Schooling for Every Learner",
            Subtitle = "Quality education through flexible open schooling programmes",
            ButtonText = "Explore Programmes",
            ButtonLink = "/programmes/secondary-level",
            DisplayOrder = 1,
            IsPublished = true
        });

        await context.CmsNews.AddRangeAsync(new CmsNews
        {
            Title = "Admission Open for 2025-26 Session",
            Description = "Applications are now open for secondary and senior secondary programmes.",
            PublishDate = DateTime.UtcNow.AddDays(-2),
            IsPublished = true
        });

        await context.CmsNotices.AddRangeAsync(
            new CmsNotice
            {
                Title = "Examination Schedule Announced",
                Content = "The examination schedule for May 2025 session has been published.",
                NoticeType = NoticeType.PublicNotice,
                PublishDate = DateTime.UtcNow.AddDays(-1),
                IsPublished = true
            },
            new CmsNotice
            {
                Title = "Holiday Notice",
                Content = "Office will remain closed on public holidays.",
                NoticeType = NoticeType.NoticeBoard,
                PublishDate = DateTime.UtcNow,
                IsPublished = true
            });

        await context.CmsDownloads.AddRangeAsync(new CmsDownload
        {
            Title = "Admission Form",
            FileUrl = "/assets/sample/admission-form.pdf",
            FileType = "PDF",
            Category = DownloadCategory.General,
            DisplayOrder = 1,
            IsPublished = true
        });

        var settings = new Dictionary<string, string>
        {
            ["footer_about"] = "Open Schooling Management System — delivering flexible, quality education for learners nationwide.",
            ["contact_address"] = "123 Education Block, New Delhi, India - 110001",
            ["contact_phone"] = "+91 11 2345 6789",
            ["contact_email"] = "info@schoolmanagement.com",
            ["social_facebook"] = "https://facebook.com",
            ["social_twitter"] = "https://twitter.com",
            ["social_youtube"] = "https://youtube.com",
            ["social_instagram"] = "https://instagram.com",
            ["google_map_embed"] = "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3504.123!2d77.2090!3d28.6139!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x0%3A0x0!2zMjjCsDM2JzUwLjAiTiA3N8KwMTInMzIuNCJF!5e0!3m2!1sen!2sin!4v1234567890"
        };

        foreach (var (key, value) in settings)
        {
            await context.SiteSettings.AddAsync(new SiteSetting { Key = key, Value = value });
        }

        await context.SaveChangesAsync();
    }

    private static CmsPage Page(string slug, string title, MenuGroup group, int order, string content, string? summary = null)
        => new()
        {
            Slug = slug,
            Title = title,
            MenuGroup = group,
            DisplayOrder = order,
            Content = content,
            Summary = summary,
            IsPublished = true
        };
}
