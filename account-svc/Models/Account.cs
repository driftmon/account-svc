using System.Text.Json.Serialization;

namespace AccountSvc.Models;

public class Account
{
    public Guid AccountId { get; set; } = Guid.CreateVersion7(); // .NET 9 feature
    public required string AccountName { get; set; }
    public required string Email { get; set; }
    public string? DisplayName { get; set; }
    public List<string> Roles { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedAt { get; set; }
}

public class AccountResponse
{
    public Guid AccountId { get; set; }
    public required string AccountName { get; set; }
    public required string Email { get; set; }
    public string? DisplayName { get; set; }
    public List<string> Roles { get; set; } = new();
}
