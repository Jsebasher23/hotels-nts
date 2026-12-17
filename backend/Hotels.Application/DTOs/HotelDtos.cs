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
    string Name,
    string City,
    string Address,
    string? Description,
    int Rating,
    string? ImageUrl);

public record UpdateHotelRequest(
    string Name,
    string City,
    string Address,
    string? Description,
    int Rating,
    string? ImageUrl);