namespace template.Domain.Entities;

public class ImpersonationAudit
{
    public Guid Id { get; set; }

    public Guid AdminId { get; set; }
    public User Admin { get; set; } = null!;

    public Guid CustomerId { get; set; }
    public User Customer { get; set; } = null!;

    public DateTime StartedAtUtc { get; set; }

    public string? Reason { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
}
