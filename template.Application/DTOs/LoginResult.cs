namespace template.Application.DTOs;

public record LoginResult(
    bool Succeeded, 
    IEnumerable<string> Errors, 
    string? AccessToken = null
);