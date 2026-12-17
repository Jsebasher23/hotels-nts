using Hotels.Application.Interfaces;
using Hotels.Domain.Entities;
using Hotels.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Hotels.Infrastructure.Repositories;

public class HotelRepository(HotelsDbContext context) : IHotelRepository
{
    public async Task<IReadOnlyList<Hotel>> GetAllAsync(string? name, int? rating, CancellationToken ct = default)
    {
        var query = context.Hotels.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(h => EF.Functions.Like(h.Name, $"%{name.Trim()}%"));

        if (rating.HasValue)
            query = query.Where(h => h.Rating == rating.Value);

        return await query.OrderBy(h => h.Name).ToListAsync(ct);
    }

    public Task<Hotel?> GetByIdAsync(int id, CancellationToken ct = default) =>
        context.Hotels.FirstOrDefaultAsync(h => h.Id == id, ct);

    public async Task<Hotel> AddAsync(Hotel hotel, CancellationToken ct = default)
    {
        context.Hotels.Add(hotel);
        await context.SaveChangesAsync(ct);
        return hotel;
    }

    public async Task UpdateAsync(Hotel hotel, CancellationToken ct = default)
    {
        context.Hotels.Update(hotel);
        await context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Hotel hotel, CancellationToken ct = default)
    {
        context.Hotels.Remove(hotel);
        await context.SaveChangesAsync(ct);
    }
}