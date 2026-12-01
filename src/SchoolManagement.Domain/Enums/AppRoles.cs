namespace SchoolManagement.Domain.Enums;

public static class AppRoles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string SchoolAdmin = "SchoolAdmin";
    public const string Student = "Student";
    public const string PublicUser = "PublicUser";

    /// <summary>Admin of the Pragyan International University website (issued by the Pragyan JWT scheme only).</summary>
    public const string PragyanAdmin = "PragyanAdmin";

    /// <summary>Authentication scheme for Pragyan tokens; separate audience from the open-schooling site.</summary>
    public const string PragyanScheme = "PragyanBearer";
}
