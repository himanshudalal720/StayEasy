namespace IdentityService.Domain.Entities;

public class RefreshToken
{
    public Guid TokenId { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiryDate { get; set; }
    public bool IsRevoked { get; set; } = false;

    public User User { get; set; } = null!;
}
