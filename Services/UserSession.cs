using Models;

namespace Services;

public static class UserSession
{
    public static AccountModel? CurrentAccount { get; set; }

    public static string Username => CurrentAccount?.Username ?? string.Empty;
}
