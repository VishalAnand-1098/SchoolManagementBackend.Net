using Microsoft.EntityFrameworkCore;
using SchoolManagement.Data.Context;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Data;

public static class SchoolAdminSeeder
{
    public static async Task SeedSchoolAdminAsync(ApplicationDbContext context)
    {
        if (await context.Schools.AnyAsync())
        {
            await SeedAdditionalDemoDataAsync(context);
            await SeedCoursesAsync(context);
            return;
        }

        var session2425 = new AcademicSession
        {
            Name = "2024-25",
            Year = 2024,
            StartDate = new DateOnly(2024, 4, 1),
            EndDate = new DateOnly(2025, 3, 31),
            IsCurrent = false,
            Status = EntityStatus.Active
        };
        var session2526 = new AcademicSession
        {
            Name = "2025-26",
            Year = 2025,
            StartDate = new DateOnly(2025, 4, 1),
            EndDate = new DateOnly(2026, 3, 31),
            IsCurrent = true,
            Status = EntityStatus.Active
        };
        await context.AcademicSessions.AddRangeAsync(session2425, session2526);

        var secClass = new AcademicClass { Name = "Secondary", Code = "SEC", DisplayOrder = 1, Status = EntityStatus.Active };
        var srClass = new AcademicClass { Name = "Senior Secondary", Code = "SRSEC", DisplayOrder = 2, Status = EntityStatus.Active };
        await context.AcademicClasses.AddRangeAsync(secClass, srClass);
        await context.SaveChangesAsync();

        var secSubjects = CreateSecSubjects(secClass.Id);
        var srSubjects = CreateSrSubjects(srClass.Id);
        await context.Subjects.AddRangeAsync(secSubjects.Concat(srSubjects));

        var schools = new[]
        {
            new School { Name = "Delhi Open School", Code = "DOS-001", Address = "Block A, Connaught Place", District = "New Delhi", State = "Delhi", ContactPhone = "+91 11 2345 6789", Status = EntityStatus.Active },
            new School { Name = "Mumbai Open Learning Centre", Code = "MOL-002", Address = "Andheri West", District = "Mumbai", State = "Maharashtra", Status = EntityStatus.Active },
            new School { Name = "Bengaluru Open Academy", Code = "BOA-003", Address = "MG Road", District = "Bengaluru", State = "Karnataka", Status = EntityStatus.Active }
        };
        await context.Schools.AddRangeAsync(schools);
        await context.SaveChangesAsync();

        var students = CreateDemoStudents(schools, secClass, srClass, session2526);
        await context.Students.AddRangeAsync(students);
        await context.SaveChangesAsync();

        await SeedExamDataForStudentsAsync(context, students, secSubjects, srSubjects, session2526);
        await SeedCoursesAsync(context);
    }

    public static async Task SeedAdditionalDemoDataAsync(ApplicationDbContext context)
    {
        if (await context.Students.AnyAsync(s => s.EnrollmentNo == "OS2025006"))
            return;

        var session = await context.AcademicSessions.FirstOrDefaultAsync(s => s.IsCurrent)
            ?? await context.AcademicSessions.OrderByDescending(s => s.Year).FirstAsync();
        var schools = await context.Schools.OrderBy(s => s.Code).ToListAsync();
        var secClass = await context.AcademicClasses.FirstAsync(c => c.Code == "SEC");
        var srClass = await context.AcademicClasses.FirstAsync(c => c.Code == "SRSEC");
        var secSubjects = await context.Subjects.Where(s => s.ClassId == secClass.Id).ToListAsync();
        var srSubjects = await context.Subjects.Where(s => s.ClassId == srClass.Id).ToListAsync();

        var existing = await context.Students.Where(s => s.SessionId == session.Id).ToListAsync();
        var toAdd = new List<Student>();

        if (!existing.Any(s => s.EnrollmentNo == "OS2025004"))
        {
            toAdd.Add(new Student { EnrollmentNo = "OS2025004", FullName = "Sneha Verma", FatherName = "Ravi Verma", MotherName = "Anita Verma", SchoolId = schools[0].Id, ClassId = secClass.Id, SessionId = session.Id, DateOfBirth = new DateOnly(2008, 11, 8), Gender = "Female" });
        }
        if (!existing.Any(s => s.EnrollmentNo == "OS2025005"))
        {
            toAdd.Add(new Student { EnrollmentNo = "OS2025005", FullName = "Vikram Singh", FatherName = "Harish Singh", MotherName = "Meena Singh", SchoolId = schools[1].Id, ClassId = srClass.Id, SessionId = session.Id, DateOfBirth = new DateOnly(2007, 3, 22), Gender = "Male" });
        }
        if (!existing.Any(s => s.EnrollmentNo == "OS2025006"))
        {
            toAdd.Add(new Student { EnrollmentNo = "OS2025006", FullName = "Kavya Reddy", FatherName = "Suresh Reddy", MotherName = "Lakshmi Reddy", SchoolId = schools[2].Id, ClassId = secClass.Id, SessionId = session.Id, DateOfBirth = new DateOnly(2009, 7, 14), Gender = "Female" });
        }

        if (toAdd.Count > 0)
        {
            await context.Students.AddRangeAsync(toAdd);
            await context.SaveChangesAsync();
            existing = await context.Students.Where(s => s.SessionId == session.Id).ToListAsync();
        }

        foreach (var student in existing)
        {
            await EnsureAdmitCardAsync(context, student, session.Id);
            if (student.EnrollmentNo is "OS2025001" or "OS2025002" or "OS2025003" or "OS2025004")
            {
                var subjects = student.ClassId == secClass.Id ? secSubjects : srSubjects;
                await EnsureResultAsync(context, student, session.Id, subjects);
            }
        }

        await context.SaveChangesAsync();
    }

    private static List<Student> CreateDemoStudents(School[] schools, AcademicClass secClass, AcademicClass srClass, AcademicSession session) =>
    [
        new() { EnrollmentNo = "OS2025001", FullName = "Rahul Sharma", FatherName = "Amit Sharma", MotherName = "Sunita Sharma", SchoolId = schools[0].Id, ClassId = secClass.Id, SessionId = session.Id, DateOfBirth = new DateOnly(2008, 5, 12), Gender = "Male" },
        new() { EnrollmentNo = "OS2025002", FullName = "Priya Patel", FatherName = "Raj Patel", MotherName = "Neha Patel", SchoolId = schools[1].Id, ClassId = srClass.Id, SessionId = session.Id, DateOfBirth = new DateOnly(2007, 8, 20), Gender = "Female" },
        new() { EnrollmentNo = "OS2025003", FullName = "Amit Kumar", FatherName = "Suresh Kumar", MotherName = "Pooja Kumar", SchoolId = schools[2].Id, ClassId = secClass.Id, SessionId = session.Id, DateOfBirth = new DateOnly(2009, 1, 3), Gender = "Male" },
        new() { EnrollmentNo = "OS2025004", FullName = "Sneha Verma", FatherName = "Ravi Verma", MotherName = "Anita Verma", SchoolId = schools[0].Id, ClassId = secClass.Id, SessionId = session.Id, DateOfBirth = new DateOnly(2008, 11, 8), Gender = "Female" },
        new() { EnrollmentNo = "OS2025005", FullName = "Vikram Singh", FatherName = "Harish Singh", MotherName = "Meena Singh", SchoolId = schools[1].Id, ClassId = srClass.Id, SessionId = session.Id, DateOfBirth = new DateOnly(2007, 3, 22), Gender = "Male" },
        new() { EnrollmentNo = "OS2025006", FullName = "Kavya Reddy", FatherName = "Suresh Reddy", MotherName = "Lakshmi Reddy", SchoolId = schools[2].Id, ClassId = secClass.Id, SessionId = session.Id, DateOfBirth = new DateOnly(2009, 7, 14), Gender = "Female" }
    ];

    private static async Task SeedExamDataForStudentsAsync(
        ApplicationDbContext context, List<Student> students, Subject[] secSubjects, Subject[] srSubjects, AcademicSession session)
    {
        foreach (var student in students)
        {
            await EnsureAdmitCardAsync(context, student, session.Id);
            if (student.EnrollmentNo is "OS2025001" or "OS2025002" or "OS2025003" or "OS2025004")
            {
                var subjects = student.EnrollmentNo is "OS2025002" or "OS2025005" ? srSubjects : secSubjects;
                await EnsureResultAsync(context, student, session.Id, subjects);
            }
        }
        await context.SaveChangesAsync();
    }

    private static async Task EnsureAdmitCardAsync(ApplicationDbContext context, Student student, Guid sessionId)
    {
        if (await context.AdmitCards.AnyAsync(a => a.StudentId == student.Id))
            return;

        var school = await context.Schools.FindAsync(student.SchoolId);
        await context.AdmitCards.AddAsync(new AdmitCard
        {
            StudentId = student.Id,
            SessionId = sessionId,
            HallTicketNo = $"HT-{student.EnrollmentNo}",
            ExamCenter = $"{school?.Name} Examination Centre",
            ExamCenterAddress = school?.Address,
            ExamDate = new DateOnly(2026, 3, 15),
            Instructions = "Report 30 minutes before exam. Carry this admit card and valid photo ID.",
            IsPublished = true,
            PublishedDate = DateTime.UtcNow
        });
    }

    private static async Task EnsureResultAsync(ApplicationDbContext context, Student student, Guid sessionId, IList<Subject> subjects)
    {
        if (await context.ExamResults.AnyAsync(r => r.StudentId == student.Id))
            return;

        var marks = new[] { 78m, 82m, 75m, 80m, 70m };
        var total = subjects.Sum(s => s.MaxMarks);
        var obtained = marks.Take(subjects.Count).Sum();
        var percentage = total > 0 ? Math.Round(obtained / total * 100, 2) : 0;

        var result = new ExamResult
        {
            StudentId = student.Id,
            SessionId = sessionId,
            TotalMarks = total,
            ObtainedMarks = obtained,
            Percentage = percentage,
            Division = percentage >= 60 ? "First" : percentage >= 45 ? "Second" : "Third",
            ResultStatus = "Pass",
            IsPublished = true,
            PublishedDate = DateTime.UtcNow
        };
        await context.ExamResults.AddAsync(result);
        await context.SaveChangesAsync();

        for (var i = 0; i < subjects.Count; i++)
        {
            await context.ResultSubjects.AddAsync(new ResultSubject
            {
                ExamResultId = result.Id,
                SubjectId = subjects[i].Id,
                MaxMarks = subjects[i].MaxMarks,
                ObtainedMarks = marks[i],
                Grade = "B+"
            });
        }
    }

    private static Subject[] CreateSecSubjects(Guid classId) =>
    [
        new() { ClassId = classId, Name = "English", Code = "ENG", MaxMarks = 100 },
        new() { ClassId = classId, Name = "Mathematics", Code = "MATH", MaxMarks = 100 },
        new() { ClassId = classId, Name = "Science", Code = "SCI", MaxMarks = 100 },
        new() { ClassId = classId, Name = "Social Science", Code = "SST", MaxMarks = 100 },
        new() { ClassId = classId, Name = "Hindi", Code = "HIN", MaxMarks = 100 }
    ];

    private static Subject[] CreateSrSubjects(Guid classId) =>
    [
        new() { ClassId = classId, Name = "English", Code = "ENG", MaxMarks = 100 },
        new() { ClassId = classId, Name = "Physics", Code = "PHY", MaxMarks = 100 },
        new() { ClassId = classId, Name = "Chemistry", Code = "CHE", MaxMarks = 100 },
        new() { ClassId = classId, Name = "Biology", Code = "BIO", MaxMarks = 100 },
        new() { ClassId = classId, Name = "Mathematics", Code = "MATH", MaxMarks = 100 }
    ];

    public static async Task SeedCoursesAsync(ApplicationDbContext context)
    {
        if (await context.CourseOfferings.AnyAsync())
            return;

        var schools = await context.Schools.OrderBy(s => s.Code).ToListAsync();
        var templates = new[]
        {
            ("Secondary (Class X)", "Open schooling secondary course with flexible study schedule and board examination support.", "Class X", "1 Year", 1),
            ("Senior Secondary — Science", "Physics, Chemistry, Biology/Mathematics for Class XII board examinations.", "Class XII", "1 Year", 2),
            ("Senior Secondary — Commerce", "Accountancy, Business Studies, Economics and related subjects for Class XII.", "Class XII", "1 Year", 3),
            ("Senior Secondary — Arts", "History, Political Science, Sociology and language subjects for Class XII.", "Class XII", "1 Year", 4)
        };

        foreach (var school in schools)
        {
            foreach (var (title, summary, classLevel, duration, order) in templates)
            {
                await context.CourseOfferings.AddAsync(new CourseOffering
                {
                    SchoolId = school.Id,
                    Title = title,
                    Summary = summary,
                    ClassLevel = classLevel,
                    Duration = duration,
                    DisplayOrder = order,
                    IsPublished = true,
                    Status = EntityStatus.Active
                });
            }
        }

        await context.SaveChangesAsync();
    }
}
