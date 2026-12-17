using Hotels.Domain.Entities;

namespace Hotels.Application.Interfaces
{
    public interface IHotelRepository
    {
        Task<IReadOnlyList<Hotel>> GetAllAsync(string? name, int? rating, CancellationToken cancellationToken = default);
        Task<Hotel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Hotel> AddAsync(Hotel hotel, CancellationToken cancellationToken = default);
        Task UpdateAsync(Hotel hotel, CancellationToken cancellationToken = default);
        Task DeleteAsync(Hotel hotel, CancellationToken cancellationToken = default);
    }
}
