using System.ComponentModel.DataAnnotations;

namespace Hotels.Application.DTOs;

public record LoginRequest(
    [Required] string Username,
    [Required] string Password
    );

public record LoginResponse(string Token,
    DateTime ExpiresnAt
    );
