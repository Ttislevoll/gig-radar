namespace template.Application.DTOs;

public record AuthResults(
    bool Succeeded, 
    IEnumerable<string> Errors, 
    string? AccessToken = null,
    string? RefreshToken = null
);

public record RegisterResult(bool Succeeded, IEnumerable<string> Errors);