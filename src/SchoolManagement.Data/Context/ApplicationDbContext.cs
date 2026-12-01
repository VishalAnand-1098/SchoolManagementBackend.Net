using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Entities;

namespace SchoolManagement.Data.Context;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<ApplicationUser> Users => Set<ApplicationUser>();
    public DbSet<ApplicationRole> Roles => Set<ApplicationRole>();
    public DbSet<ApplicationUserRole> UserRoles => Set<ApplicationUserRole>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<CmsPage> CmsPages => Set<CmsPage>();
    public DbSet<CmsSlider> CmsSliders => Set<CmsSlider>();
    public DbSet<CmsNews> CmsNews => Set<CmsNews>();
    public DbSet<CmsNotice> CmsNotices => Set<CmsNotice>();
    public DbSet<CmsDownload> CmsDownloads => Set<CmsDownload>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<School> Schools => Set<School>();
    public DbSet<AcademicSession> AcademicSessions => Set<AcademicSession>();
    public DbSet<AcademicClass> AcademicClasses => Set<AcademicClass>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<StudentSubject> StudentSubjects => Set<StudentSubject>();
    public DbSet<AdmitCard> AdmitCards => Set<AdmitCard>();
    public DbSet<ExamResult> ExamResults => Set<ExamResult>();
    public DbSet<ResultSubject> ResultSubjects => Set<ResultSubject>();
    public DbSet<CourseOffering> CourseOfferings => Set<CourseOffering>();

    // Pragyan International University website (separate tables)
    public DbSet<Domain.Entities.Pragyan.PragyanAdmin> PragyanAdmins => Set<Domain.Entities.Pragyan.PragyanAdmin>();
    public DbSet<Domain.Entities.Pragyan.PragyanStudent> PragyanStudents => Set<Domain.Entities.Pragyan.PragyanStudent>();
    public DbSet<Domain.Entities.Pragyan.PragyanContactMessage> PragyanContactMessages => Set<Domain.Entities.Pragyan.PragyanContactMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Domain.Common.BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedDate = DateTime.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
