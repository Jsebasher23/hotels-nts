using Hotels.Application.DTOs;

namespace Hotels.Application.Interfaces;

public interface IHotelService
{
    Task<IReadOnlyList<HotelDto>> GetAllAsync(string? name, int? rating, CancellationToken cancellationToken = default);
    Task<HotelDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<HotelDto> CreateAsync(CreateHotelRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, UpdateHotelRequest request, CancellationToken cancellationToken= default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
