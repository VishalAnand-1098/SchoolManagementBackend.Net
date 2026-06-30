using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Domain.Entities;

namespace SchoolManagement.Data.Configurations;

public class CmsPageConfiguration : IEntityTypeConfiguration<CmsPage>
{
    public void Configure(EntityTypeBuilder<CmsPage> builder)
    {
        builder.ToTable("cms_pages");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.Property(x => x.Slug).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(300).IsRequired();
        builder.Property(x => x.Summary).HasMaxLength(1000);
        builder.Property(x => x.MetaDescription).HasMaxLength(500);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class CmsSliderConfiguration : IEntityTypeConfiguration<CmsSlider>
{
    public void Configure(EntityTypeBuilder<CmsSlider> builder)
    {
        builder.ToTable("cms_sliders");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(300).IsRequired();
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class CmsNewsConfiguration : IEntityTypeConfiguration<CmsNews>
{
    public void Configure(EntityTypeBuilder<CmsNews> builder)
    {
        builder.ToTable("cms_news");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(300).IsRequired();
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class CmsNoticeConfiguration : IEntityTypeConfiguration<CmsNotice>
{
    public void Configure(EntityTypeBuilder<CmsNotice> builder)
    {
        builder.ToTable("cms_notices");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(300).IsRequired();
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class CmsDownloadConfiguration : IEntityTypeConfiguration<CmsDownload>
{
    public void Configure(EntityTypeBuilder<CmsDownload> builder)
    {
        builder.ToTable("cms_downloads");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(300).IsRequired();
        builder.Property(x => x.FileUrl).HasMaxLength(1000).IsRequired();
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class SiteSettingConfiguration : IEntityTypeConfiguration<SiteSetting>
{
    public void Configure(EntityTypeBuilder<SiteSetting> builder)
    {
        builder.ToTable("site_settings");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Key).IsUnique();
        builder.Property(x => x.Key).HasMaxLength(100).IsRequired();
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
{
    public void Configure(EntityTypeBuilder<ContactMessage> builder)
    {
        builder.ToTable("contact_messages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(256).IsRequired();
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
