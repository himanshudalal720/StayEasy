namespace IdentityService.Application.DTOs.Admin;

public class UpdateUserStatusDto
{
    public string Status { get; set; } = string.Empty; // Active | Inactive
}
