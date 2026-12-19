namespace Hotels.Infrastructure.Auth;

public class AdminCredentials
{
    public const string SectionName = "AdminUser";

    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
