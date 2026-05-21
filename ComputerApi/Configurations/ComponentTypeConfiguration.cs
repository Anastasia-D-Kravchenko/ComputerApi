using ComputerApi.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComputerApi.Configurations;

public class ComponentTypeConfiguration : IEntityTypeConfiguration<ComponentType>
{
    public void Configure(EntityTypeBuilder<ComponentType> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Abbreviation).IsRequired().HasMaxLength(30);
        builder.Property(t => t.Name).IsRequired().HasMaxLength(150);

        builder.ToTable("ComponentTypes");

        builder.HasData(new List<ComponentType>
        {
            new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Processor" },
            new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Card" },
            new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Memory" }
        });
    }
}
