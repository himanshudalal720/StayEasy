namespace AdminService.Domain.Entities;

/// <summary>
/// Read-model projection of Identity Service users, synced via RabbitMQ events.
/// </summary>
public class AdminUser
{
    public Guid UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public DateTime CreatedAt { get; set; }
}
