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
            await SeedSampleAdmitCardAsync(context);
            await SeedSampleResultAsync(context);
            await EnsureSchoolLogosAsync(context);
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
        await SeedSampleAdmitCardAsync(context);
        await SeedSampleResultAsync(context);
        await EnsureSchoolLogosAsync(context);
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
            ExamCenterCode = school?.Code ?? "101020",
            ExamCenterAddress = school?.Address,
            ExamDate = new DateOnly(2026, 3, 15),
            Instructions = "1. Candidates must carefully check all particulars printed on this admit card and report any discrepancy immediately.\n2. This card is valid only after the photograph and signature are attested by the Principal/Director.\n3. Carry this admit card to the examination centre on every exam day.",
            IsPublished = true,
            PublishedDate = DateTime.UtcNow
        });
    }

    /// <summary>
    /// Seeds a published sample admit card with base64 student photo for end-to-end testing.
    /// </summary>
    public static async Task SeedSampleAdmitCardAsync(ApplicationDbContext context)
    {
        const string enrollmentNo = "101020123456";
        if (await context.Students.AnyAsync(s => s.EnrollmentNo == enrollmentNo))
        {
            var existing = await context.Students
                .Include(s => s.AdmitCard)
                .FirstAsync(s => s.EnrollmentNo == enrollmentNo);

            var preferredSchool = await context.Schools.FirstOrDefaultAsync(s => s.Code == "DOS-001");
            if (preferredSchool is not null && existing.SchoolId != preferredSchool.Id)
                existing.SchoolId = preferredSchool.Id;

            if (string.IsNullOrWhiteSpace(existing.PhotoUrl))
            {
                existing.PhotoUrl = SampleStudentPhotoBase64;
            }

            if (existing.AdmitCard is null)
            {
                await context.AdmitCards.AddAsync(new AdmitCard
                {
                    StudentId = existing.Id,
                    SessionId = existing.SessionId,
                    HallTicketNo = "12345678",
                    ExamCenter = "Delhi Open School Examination Centre",
                    ExamCenterCode = "101020",
                    ExamDate = new DateOnly(2026, 5, 15),
                    Instructions = "1. Candidates must carefully check all particulars printed on this admit card.\n2. This admit card is valid only after photograph and signature attestation.",
                    IsPublished = true,
                    PublishedDate = DateTime.UtcNow
                });
            }
            else if (string.IsNullOrWhiteSpace(existing.AdmitCard.ExamCenterCode))
            {
                existing.AdmitCard.ExamCenterCode = "101020";
            }

            await context.SaveChangesAsync();
            return;
        }

        var session = await context.AcademicSessions.FirstOrDefaultAsync(s => s.IsCurrent)
            ?? await context.AcademicSessions.OrderByDescending(s => s.Year).FirstOrDefaultAsync();
        var school = await context.Schools.FirstOrDefaultAsync(s => s.Code == "DOS-001")
            ?? await context.Schools.OrderBy(s => s.Code).FirstOrDefaultAsync();
        var secClass = await context.AcademicClasses.FirstOrDefaultAsync(c => c.Code == "SEC")
            ?? await context.AcademicClasses.OrderBy(c => c.DisplayOrder).FirstOrDefaultAsync();

        if (session is null || school is null || secClass is null)
            return;

        var student = new Student
        {
            EnrollmentNo = enrollmentNo,
            FullName = "KUNDAN KUMAR THAKUR",
            FatherName = "SANJAY THAKUR",
            MotherName = "KUSUM DEVI",
            DateOfBirth = new DateOnly(1989, 12, 1),
            Gender = "Male",
            PhotoUrl = SampleStudentPhotoBase64,
            SchoolId = school.Id,
            ClassId = secClass.Id,
            SessionId = session.Id,
            Status = EntityStatus.Active
        };
        await context.Students.AddAsync(student);
        await context.SaveChangesAsync();

        await context.AdmitCards.AddAsync(new AdmitCard
        {
            StudentId = student.Id,
            SessionId = session.Id,
            HallTicketNo = "12345678",
            ExamCenter = "Delhi Open School Examination Centre",
            ExamCenterCode = "101020",
            ExamCenterAddress = school.Address,
            ExamDate = new DateOnly(2026, 5, 15),
            Instructions = "1. Candidates must carefully check all particulars printed on this admit card and report any discrepancy immediately to the concerned authority.\n2. This admit card is valid only after the photograph and signature of the candidate are attested by the Principal/Director of the Study Centre.\n3. Candidate and Principal/Director are required to affix their signatures in the spaces provided.",
            IsPublished = true,
            PublishedDate = DateTime.UtcNow
        });
        await context.SaveChangesAsync();
    }

    // Small SVG avatar stored as data-URI (base64) for admit-card photo testing
    private const string SampleStudentPhotoBase64 =
        "data:image/svg+xml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHdpZHRoPSIxMjAiIGhlaWdodD0iMTUwIiB2aWV3Qm94PSIwIDAgMTIwIDE1MCI+PHJlY3Qgd2lkdGg9IjEyMCIgaGVpZ2h0PSIxNTAiIGZpbGw9IiNkYmVhZmUiLz48Y2lyY2xlIGN4PSI2MCIgY3k9IjUyIiByPSIyOCIgZmlsbD0iIzQ3NTY5OSIvPjxwYXRoIGQ9Ik0yMCAxMzVjMC0yNiAxOC00NiA0MC00NnM0MCAyMCA0MCA0NiIgZmlsbD0iIzQ3NTY5OSIvPjwvc3ZnPg==";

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
            Division = percentage >= 60 ? "FIRST DIVISION" : percentage >= 45 ? "SECOND DIVISION" : percentage >= 33 ? "THIRD DIVISION" : "FAIL",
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
                TheoryMarks = marks[i],
                PracticalMarks = null,
                ObtainedMarks = marks[i],
                Grade = "B+"
            });
        }
    }

    private static Subject[] CreateSecSubjects(Guid classId) =>
    [
        new() { ClassId = classId, Name = "Hindi", Code = "205", MaxMarks = 100 },
        new() { ClassId = classId, Name = "Mathematics", Code = "208", MaxMarks = 100 },
        new() { ClassId = classId, Name = "Social Science", Code = "207", MaxMarks = 100 },
        new() { ClassId = classId, Name = "Science", Code = "210", MaxMarks = 100 },
        new() { ClassId = classId, Name = "Computer Science & Information Technology", Code = "202", MaxMarks = 100 },
        new() { ClassId = classId, Name = "English", Code = "201", MaxMarks = 100 }
    ];

    private static Subject[] CreateSrSubjects(Guid classId) =>
    [
        new() { ClassId = classId, Name = "English", Code = "301", MaxMarks = 100 },
        new() { ClassId = classId, Name = "Physics", Code = "312", MaxMarks = 100 },
        new() { ClassId = classId, Name = "Chemistry", Code = "313", MaxMarks = 100 },
        new() { ClassId = classId, Name = "Biology", Code = "314", MaxMarks = 100 },
        new() { ClassId = classId, Name = "Mathematics", Code = "311", MaxMarks = 100 }
    ];

    /// <summary>
    /// Seeds a published ONLINE RESULT sample matching the NIOSDL-style card for enrollment 101020123456.
    /// </summary>
    public static async Task SeedSampleResultAsync(ApplicationDbContext context)
    {
        const string enrollmentNo = "101020123456";
        var student = await context.Students
            .Include(s => s.ExamResult)
            .FirstOrDefaultAsync(s => s.EnrollmentNo == enrollmentNo);
        if (student is null)
            return;

        if (string.IsNullOrWhiteSpace(student.Nationality))
            student.Nationality = "INDIAN";

        var secClassId = student.ClassId;
        var subjects = await context.Subjects
            .Where(s => s.ClassId == secClassId && s.Status == EntityStatus.Active)
            .ToListAsync();

        // Ensure CSIT exists for sample card fidelity
        if (!subjects.Any(s => s.Code == "202" || s.Name.Contains("Computer")))
        {
            var cs = new Subject
            {
                ClassId = secClassId,
                Name = "Computer Science & Information Technology",
                Code = "202",
                MaxMarks = 100,
                Status = EntityStatus.Active
            };
            await context.Subjects.AddAsync(cs);
            await context.SaveChangesAsync();
            subjects.Add(cs);
        }

        // Prefer NIOS-style codes when present; otherwise use all class subjects
        Subject? Find(params string[] keys) =>
            subjects.FirstOrDefault(s => keys.Any(k =>
                s.Code.Equals(k, StringComparison.OrdinalIgnoreCase) ||
                s.Name.Contains(k, StringComparison.OrdinalIgnoreCase)));

        var lines = new (Subject? Subject, decimal Theory, decimal? Practical, string Grade)[]
        {
            (Find("205", "Hindi"), 66, null, "A"),
            (Find("208", "Mathematics", "Math"), 76, null, "A"),
            (Find("207", "Social"), 80, null, "A"),
            (Find("210", "Science"), 75, null, "A"),
            (Find("202", "Computer"), 42, 30m, "A"),
            (Find("201", "English", "ENG"), 48, 30m, "A")
        };

        var valid = lines.Where(l => l.Subject is not null).ToList();
        if (valid.Count == 0)
            return;

        if (student.ExamResult is not null)
        {
            // Refresh sample marks if already present
            var existingLines = await context.ResultSubjects
                .Where(rs => rs.ExamResultId == student.ExamResult.Id)
                .ToListAsync();
            foreach (var line in existingLines)
                line.IsDeleted = true;

            var total = valid.Sum(v => v.Subject!.MaxMarks);
            var obtained = valid.Sum(v => v.Theory + (v.Practical ?? 0));
            student.ExamResult.TotalMarks = total;
            student.ExamResult.ObtainedMarks = obtained;
            student.ExamResult.Percentage = total > 0 ? Math.Round(obtained / total * 100, 2) : 0;
            student.ExamResult.Division = "FIRST DIVISION";
            student.ExamResult.ResultStatus = "PASS";
            student.ExamResult.IsPublished = true;
            student.ExamResult.PublishedDate = DateTime.UtcNow;

            foreach (var (subject, theory, practical, grade) in valid)
            {
                await context.ResultSubjects.AddAsync(new ResultSubject
                {
                    ExamResultId = student.ExamResult.Id,
                    SubjectId = subject!.Id,
                    MaxMarks = subject.MaxMarks,
                    TheoryMarks = theory,
                    PracticalMarks = practical,
                    ObtainedMarks = theory + (practical ?? 0),
                    Grade = grade
                });
            }

            await context.SaveChangesAsync();
            return;
        }

        {
            var total = valid.Sum(v => v.Subject!.MaxMarks);
            var obtained = valid.Sum(v => v.Theory + (v.Practical ?? 0));
            var result = new ExamResult
            {
                StudentId = student.Id,
                SessionId = student.SessionId,
                TotalMarks = total,
                ObtainedMarks = obtained,
                Percentage = total > 0 ? Math.Round(obtained / total * 100, 2) : 0,
                Division = "FIRST DIVISION",
                ResultStatus = "PASS",
                IsPublished = true,
                PublishedDate = DateTime.UtcNow
            };
            await context.ExamResults.AddAsync(result);
            await context.SaveChangesAsync();

            foreach (var (subject, theory, practical, grade) in valid)
            {
                await context.ResultSubjects.AddAsync(new ResultSubject
                {
                    ExamResultId = result.Id,
                    SubjectId = subject!.Id,
                    MaxMarks = subject.MaxMarks,
                    TheoryMarks = theory,
                    PracticalMarks = practical,
                    ObtainedMarks = theory + (practical ?? 0),
                    Grade = grade
                });
            }

            await context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Ensures each demo school has a distinct base64 logo for admit card / result branding.
    /// </summary>
    public static async Task EnsureSchoolLogosAsync(ApplicationDbContext context)
    {
        var schools = await context.Schools.Where(s => s.LogoUrl == null || s.LogoUrl == "").ToListAsync();
        if (schools.Count == 0)
            return;

        foreach (var school in schools)
        {
            school.LogoUrl = school.Code switch
            {
                "DOS-001" => SampleSchoolLogo("DOS", "#1d4ed8"),
                "MOL-002" => SampleSchoolLogo("MOL", "#047857"),
                "BOA-003" => SampleSchoolLogo("BOA", "#b45309"),
                _ => SampleSchoolLogo(school.Code.Length >= 3 ? school.Code[..3] : school.Code, "#334155")
            };
        }

        await context.SaveChangesAsync();
    }

    private static string SampleSchoolLogo(string initials, string color)
    {
        var svg =
            $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"120\" height=\"120\" viewBox=\"0 0 120 120\">" +
            $"<circle cx=\"60\" cy=\"60\" r=\"56\" fill=\"#fff\" stroke=\"{color}\" stroke-width=\"6\"/>" +
            $"<circle cx=\"60\" cy=\"60\" r=\"44\" fill=\"{color}\"/>" +
            $"<text x=\"60\" y=\"68\" text-anchor=\"middle\" font-family=\"Arial\" font-size=\"28\" font-weight=\"700\" fill=\"#fff\">{initials}</text>" +
            $"</svg>";
        return "data:image/svg+xml;base64," + Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(svg));
    }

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
