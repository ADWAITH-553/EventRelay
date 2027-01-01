
namespace EventRelay.Application.Customers.DTOs;

public record CustomerDto(
    Guid Id,
    string Name,
    string Email,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
