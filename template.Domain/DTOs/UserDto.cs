namespace template.Domain.DTOs;

public record UserDto(
    Guid Id,
    string Email,
    IReadOnlyList<string> Roles
);