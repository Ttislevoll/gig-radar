using System.Text.Json.Serialization;

namespace template.Domain;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = string.Empty;
    [JsonIgnore] public string PasswordHash { get; set; }
    public Role Role { get; set; }
}