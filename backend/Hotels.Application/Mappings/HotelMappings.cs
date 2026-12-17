using Hotels.Application.DTOs;
using Hotels.Domain.Entities;

namespace Hotels.Application.Mappings;

public static class HotelMappings
{
    public static HotelDto ToDto(this Hotel h) =>
        new(h.Id, h.Name, h.City, h.Address, h.Description, h.Rating, h.ImageUrl);

    public static Hotel ToEntity(this CreateHotelRequest request) => new()
    {
        Name = request.Name.Trim(),
        City = request.City.Trim(),
        Address = request.Address.Trim(),
        Description = request.Description?.Trim(),
        Rating = request.Rating,
        ImageUrl = request.ImageUrl?.Trim(),
        CreatedAt = DateTime.UtcNow,
    };

    public static void ApplyTo(this UpdateHotelRequest request, Hotel hotel)
    {
        hotel.Name = request.Name.Trim();
        hotel.City = request.City.Trim();
        hotel.Address = request.Address.Trim();
        hotel.Description = request.Description?.Trim();
        hotel.Rating = request.Rating;
        hotel.ImageUrl = request.ImageUrl?.Trim();
    }
}
