using ComputerApi.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComputerApi.Configurations;

public class ComponentManufacturerConfiguration : IEntityTypeConfiguration<ComponentManufacturer>
{
    public void Configure(EntityTypeBuilder<ComponentManufacturer> builder)
    {
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Abbreviation).IsRequired().HasMaxLength(30);
        builder.Property(m => m.FullName).IsRequired().HasMaxLength(300);
        builder.Property(m => m.FoundationDate).IsRequired();

        builder.ToTable("ComponentManufacturers");

        builder.HasData(new List<ComponentManufacturer>
        {
            new ComponentManufacturer
            {
                Id = 1, Abbreviation = "AMD", FullName = "Advanced Micro Devices",
                FoundationDate = new DateOnly(1969, 5, 1)
            },
            new ComponentManufacturer
            {
                Id = 2, Abbreviation = "NV", FullName = "NVIDIA Corporation",
                FoundationDate = new DateOnly(1993, 4, 5)
            },
            new ComponentManufacturer
            {
                Id = 3, Abbreviation = "COR", FullName = "Corsair Gaming Inc.",
                FoundationDate = new DateOnly(1994, 1, 1)
            }
        });
    }
}
