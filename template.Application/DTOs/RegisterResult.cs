namespace template.Application.DTOs;

public record RegisterResult(bool Succeeded, IEnumerable<string> Errors);