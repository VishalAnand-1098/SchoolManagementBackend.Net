using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Domain.Entities.Pragyan;

namespace SchoolManagement.Data.Configurations;

public class PragyanAdminConfiguration : IEntityTypeConfiguration<PragyanAdmin>
{
    public void Configure(EntityTypeBuilder<PragyanAdmin> builder)
    {
        builder.ToTable("pragyan_admins");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Username).IsUnique();
        builder.Property(x => x.Username).HasMaxLength(100).IsRequired();
        builder.Property(x => x.FullName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(200);
        builder.Property(x => x.PasswordHash).IsRequired();
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class PragyanStudentConfiguration : IEntityTypeConfiguration<PragyanStudent>
{
    public void Configure(EntityTypeBuilder<PragyanStudent> builder)
    {
        builder.ToTable("pragyan_students");
        builder.HasKey(x => x.Id);
        // Partial unique index so a soft-deleted student doesn't block re-using its enrollment no.
        builder.HasIndex(x => x.EnrollmentNo).IsUnique().HasFilter("\"IsDeleted\" = false");
        builder.Property(x => x.EnrollmentNo).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RollNo).HasMaxLength(50);
        builder.Property(x => x.StudentName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.FatherName).HasMaxLength(200);
        builder.Property(x => x.MotherName).HasMaxLength(200);
        builder.Property(x => x.Gender).HasMaxLength(20);
        builder.Property(x => x.Category).HasMaxLength(30);
        builder.Property(x => x.Mobile).HasMaxLength(20);
        builder.Property(x => x.Email).HasMaxLength(200);
        builder.Property(x => x.Address).HasMaxLength(500);
        builder.Property(x => x.City).HasMaxLength(100);
        builder.Property(x => x.State).HasMaxLength(100);
        builder.Property(x => x.Pincode).HasMaxLength(10);
        builder.Property(x => x.Course).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Branch).HasMaxLength(150);
        builder.Property(x => x.Session).HasMaxLength(20);
        builder.Property(x => x.Semester).HasMaxLength(20);
        builder.Property(x => x.Status).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Remarks).HasMaxLength(1000);
        builder.Property(x => x.Examination).HasMaxLength(200);
        builder.Property(x => x.ResultStatus).HasMaxLength(30);
        builder.Property(x => x.Division).HasMaxLength(50);
        builder.Property(x => x.PhotoData).HasColumnType("text");
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class PragyanContactMessageConfiguration : IEntityTypeConfiguration<PragyanContactMessage>
{
    public void Configure(EntityTypeBuilder<PragyanContactMessage> builder)
    {
        builder.ToTable("pragyan_contact_messages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Phone).HasMaxLength(20);
        builder.Property(x => x.Email).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Subject).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Message).HasMaxLength(4000).IsRequired();
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
