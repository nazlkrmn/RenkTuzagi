namespace RenkTuzagi.Models;

/// <summary>
/// Giriş yapan kullanıcının uygulama içinde taşınan temel bilgileri.
/// Parola bu sınıfta tutulmaz.
/// </summary>
public sealed class AppUser
{
    public int UserId { get; init; }
    public string Username { get; init; } = string.Empty;
}
