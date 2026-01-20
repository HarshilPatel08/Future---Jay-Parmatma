namespace Auth.Domain;

/// <summary>
/// Role constants
/// </summary>
public static class Roles
{
    public const string User = "USER";
    public const string Organizer = "ORGANIZER";
    public const string Admin = "ADMIN";
    public const string SubAdmin = "SUB_ADMIN";

    /// <summary>
    /// Gets all roles as a list
    /// </summary>
    public static IReadOnlyCollection<string> GetAll()
    {
        return new[] { User, Organizer, Admin, SubAdmin };
    }
}


