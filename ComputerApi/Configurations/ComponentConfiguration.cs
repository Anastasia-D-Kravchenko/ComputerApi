using ComputerApi.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComputerApi.Configurations;

public class ComponentConfiguration : IEntityTypeConfiguration<Component>
{
    public void Configure(EntityTypeBuilder<Component> builder)
    {
        builder.HasKey(c => c.Code);
        builder.Property(c => c.Code).HasColumnType("char(10)").IsRequired();
        builder.Property(c => c.Name).IsRequired().HasMaxLength(300);
        builder.Property(c => c.Description).IsRequired();

        builder.HasOne(c => c.Manufacturer)
            .WithMany(m => m.Components)
            .HasForeignKey(c => c.ComponentManufacturersId);

        builder.HasOne(c => c.ComponentType)
            .WithMany(t => t.Components)
            .HasForeignKey(c => c.ComponentTypesId);

        builder.ToTable("Components");

        builder.HasData(new List<Component>
        {
            new Component
            {
                Code = "CPU0000001", Name = "Ryzen 7 7800X3D",
                Description = "8-core gaming processor",
                ComponentManufacturersId = 1, ComponentTypesId = 1
            },
            new Component
            {
                Code = "GPU0000001", Name = "RTX 4080 Super",
                Description = "High-end gaming graphics card",
                ComponentManufacturersId = 2, ComponentTypesId = 2
            },
            new Component
            {
                Code = "RAM0000001", Name = "Corsair Vengeance DDR5 16GB",
                Description = "DDR5 RAM module 16GB",
                ComponentManufacturersId = 3, ComponentTypesId = 3
            }
        });
    }
}
