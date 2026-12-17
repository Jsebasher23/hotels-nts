using Hotels.Application.DTOs;
using Hotels.Application.Interfaces;
using Hotels.Application.Mappings;

namespace Hotels.Application.Services;

public class HotelService(IHotelRepository repository) : IHotelService
{
    public async Task<IReadOnlyList<HotelDto>> GetAllAsync(string? name, int? rating, CancellationToken cancellationToken = default)
    {
        var hotels = await repository.GetAllAsync(name, rating, cancellationToken);
        return hotels.Select(m => m.ToDto()).ToList();
    }
    public async Task<HotelDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var hotel = await repository.GetByIdAsync(id, cancellationToken);
        return hotel?.ToDto();
    }

    public async Task<HotelDto> CreateAsync(CreateHotelRequest request, CancellationToken cancellationToken = default)
    {
        var hotel = await repository.AddAsync(request.ToEntity(), cancellationToken);
        return hotel.ToDto();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var hotel = await repository.GetByIdAsync(id, cancellationToken);
        if (hotel is null) return false;

        await repository.DeleteAsync(hotel, cancellationToken);
        return true;
    }

    public async Task<bool> UpdateAsync(int id, UpdateHotelRequest request, CancellationToken cancellationToken = default)
    {
        var hotel = await repository.GetByIdAsync(id, cancellationToken);
        if (hotel is null) return false;

        request.ApplyTo(hotel);
        await repository.UpdateAsync(hotel, cancellationToken);
        return true;
    }
}
