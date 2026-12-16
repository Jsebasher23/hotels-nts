using Hotels.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hotels.Infrastructure.Persistence.Configurations;

public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> builder)
    {
        builder.ToTable("Hotels");
        builder.HasKey(h => h.Id);

        builder.Property(h => h.Name).IsRequired().HasMaxLength(150);
        builder.Property(h => h.City).IsRequired().HasMaxLength(100);
        builder.Property(h => h.Address).IsRequired().HasMaxLength(200);
        builder.Property(h => h.Description).HasMaxLength(1000);
        builder.Property(h => h.ImageUrl).HasMaxLength(500);
        builder.Property(h => h.Rating).IsRequired();

        builder.HasIndex(h => h.Name);

        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        builder.HasData(
            new Hotel { Id = 1, Name = "Hotel Andino", City = "Bogotá", Address = "Calle 85 #12-30", Rating = 5, Description = "Hotel ejecutivo en la zona rosa.", CreatedAt = seedDate },
            new Hotel { Id = 2, Name = "Hotel Caribe Mar", City = "Cartagena", Address = "Av. San Martín #8-40", Rating = 4, Description = "Frente al mar en Bocagrande.", CreatedAt = seedDate },
            new Hotel { Id = 3, Name = "Hotel Café Real", City = "Medellín", Address = "Cra 43A #7-50", Rating = 3, Description = "Ubicado en El Poblado.", CreatedAt = seedDate }
        );
    }
}