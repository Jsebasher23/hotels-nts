using System.ComponentModel.DataAnnotations;

namespace Hotels.Application.DTOs;

public record HotelDto(
    int Id,
    string Name,
    string City,
    string Address,
    string? Description,
    int Rating,
    string? ImageUrl);

public record CreateHotelRequest(
    [Required, StringLength(150, MinimumLength = 2)] string Name,
    [Required, StringLength(100)] string City,
    [Required, StringLength(200)] string Address,
    [StringLength(1000)] string? Description,
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")] int Rating,
    [Url, StringLength(500)] string? ImageUrl);

public record UpdateHotelRequest(
    [Required, StringLength(150, MinimumLength = 2)] string Name,
    [Required, StringLength(100)] string City,
    [Required, StringLength(200)] string Address,
    [StringLength(1000)] string? Description,
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")] int Rating,
    [Url, StringLength(500)] string? ImageUrl);