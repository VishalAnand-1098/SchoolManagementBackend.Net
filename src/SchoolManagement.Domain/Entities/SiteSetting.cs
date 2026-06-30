namespace SchoolManagement.Domain.Entities;

public class SiteSetting : Common.BaseEntity
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
