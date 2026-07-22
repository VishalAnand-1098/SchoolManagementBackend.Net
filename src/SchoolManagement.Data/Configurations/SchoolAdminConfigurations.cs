using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Domain.Entities;

namespace SchoolManagement.Data.Configurations;

public class SchoolConfiguration : IEntityTypeConfiguration<School>
{
    public void Configure(EntityTypeBuilder<School> builder)
    {
        builder.ToTable("schools");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Code).IsUnique();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Code).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Address).HasMaxLength(500);
        builder.Property(x => x.District).HasMaxLength(100);
        builder.Property(x => x.State).HasMaxLength(100);
        builder.Property(x => x.LogoUrl).HasColumnType("text");
        builder.Property(x => x.DirectorName).HasMaxLength(200);
        builder.Property(x => x.DirectorPhotoUrl).HasColumnType("text");
        builder.Property(x => x.DirectorPan).HasMaxLength(20);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class AcademicSessionConfiguration : IEntityTypeConfiguration<AcademicSession>
{
    public void Configure(EntityTypeBuilder<AcademicSession> builder)
    {
        builder.ToTable("academic_sessions");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Name).IsUnique();
        builder.Property(x => x.Name).HasMaxLength(50).IsRequired();
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class AcademicClassConfiguration : IEntityTypeConfiguration<AcademicClass>
{
    public void Configure(EntityTypeBuilder<AcademicClass> builder)
    {
        builder.ToTable("academic_classes");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Name).IsUnique();
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class SubjectConfiguration : IEntityTypeConfiguration<Subject>
{
    public void Configure(EntityTypeBuilder<Subject> builder)
    {
        builder.ToTable("subjects");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Code).IsUnique();
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Code).HasMaxLength(20).IsRequired();
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("students");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.AcknowledgementNo).IsUnique();
        builder.HasIndex(x => new { x.EnrollmentNo, x.SessionId })
            .IsUnique()
            .HasFilter("\"EnrollmentNo\" <> ''");
        builder.Property(x => x.AcknowledgementNo).HasMaxLength(30).IsRequired();
        builder.Property(x => x.EnrollmentNo).HasMaxLength(50).IsRequired();
        builder.Property(x => x.FullName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.FatherName).HasMaxLength(200);
        builder.Property(x => x.MotherName).HasMaxLength(200);
        builder.Property(x => x.Gender).HasMaxLength(20);
        builder.Property(x => x.Nationality).HasMaxLength(50);
        builder.Property(x => x.Address).HasMaxLength(500);
        builder.Property(x => x.PhotoUrl).HasColumnType("text");
        builder.HasOne(x => x.School).WithMany(s => s.Students).HasForeignKey(x => x.SchoolId);
        builder.HasOne(x => x.Class).WithMany(c => c.Students).HasForeignKey(x => x.ClassId);
        builder.HasOne(x => x.Session).WithMany(s => s.Students).HasForeignKey(x => x.SessionId);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class StudentSubjectConfiguration : IEntityTypeConfiguration<StudentSubject>
{
    public void Configure(EntityTypeBuilder<StudentSubject> builder)
    {
        builder.ToTable("student_subjects");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.StudentId, x.SubjectId }).IsUnique();
        builder.HasOne(x => x.Student).WithMany(s => s.StudentSubjects).HasForeignKey(x => x.StudentId);
        builder.HasOne(x => x.Subject).WithMany().HasForeignKey(x => x.SubjectId);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class AdmitCardConfiguration : IEntityTypeConfiguration<AdmitCard>
{
    public void Configure(EntityTypeBuilder<AdmitCard> builder)
    {
        builder.ToTable("admit_cards");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.StudentId).IsUnique();
        builder.Property(x => x.HallTicketNo).HasMaxLength(50);
        builder.Property(x => x.ExamCenter).HasMaxLength(300);
        builder.Property(x => x.ExamCenterCode).HasMaxLength(50);
        builder.HasOne(x => x.Student).WithOne(s => s.AdmitCard).HasForeignKey<AdmitCard>(x => x.StudentId);
        builder.HasOne(x => x.Session).WithMany().HasForeignKey(x => x.SessionId);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class ExamResultConfiguration : IEntityTypeConfiguration<ExamResult>
{
    public void Configure(EntityTypeBuilder<ExamResult> builder)
    {
        builder.ToTable("exam_results");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.StudentId).IsUnique();
        builder.Property(x => x.Division).HasMaxLength(50);
        builder.Property(x => x.ResultStatus).HasMaxLength(30);
        builder.HasOne(x => x.Student).WithOne(s => s.ExamResult).HasForeignKey<ExamResult>(x => x.StudentId);
        builder.HasOne(x => x.Session).WithMany().HasForeignKey(x => x.SessionId);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class ResultSubjectConfiguration : IEntityTypeConfiguration<ResultSubject>
{
    public void Configure(EntityTypeBuilder<ResultSubject> builder)
    {
        builder.ToTable("result_subjects");
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.ExamResult).WithMany(r => r.Subjects).HasForeignKey(x => x.ExamResultId);
        builder.HasOne(x => x.Subject).WithMany().HasForeignKey(x => x.SubjectId);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class CourseOfferingConfiguration : IEntityTypeConfiguration<CourseOffering>
{
    public void Configure(EntityTypeBuilder<CourseOffering> builder)
    {
        builder.ToTable("course_offerings");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Summary).HasMaxLength(1000);
        builder.Property(x => x.ClassLevel).HasMaxLength(100);
        builder.Property(x => x.Duration).HasMaxLength(100);
        builder.HasOne(x => x.School).WithMany().HasForeignKey(x => x.SchoolId);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
