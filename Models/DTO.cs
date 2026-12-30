namespace UserTaskApi.Models;

public record UserCreateDto(string Username, string Email, string Password);
public record UserUpdateDto(string? Username, string? Email);
public record TaskCreateDto(string Title, string Description, Guid UserId);
