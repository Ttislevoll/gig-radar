namespace template.Domain.Entities.Auth;

public class ImpersonationRequest
{
    public Guid AdminId { get; set; }
    public Guid CustomerId  { get; set; }
    public required string Reason  { get; set; }
    public required string IpAddress { get; set; }
    public required string UserAgent { get; set; }
}