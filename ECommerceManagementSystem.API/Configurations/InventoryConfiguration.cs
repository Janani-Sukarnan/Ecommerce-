
using ECommerceManagementSystem.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceManagementSystem.API.Configurations;

public class InventoryConfiguration : IEntityTypeConfiguration<Inventory>
{
    public void Configure(EntityTypeBuilder<Inventory> builder)
    {
        builder.ToTable("Inventory", table =>
        {
            table.HasCheckConstraint(
                "CK_Inventory_AvailableStock",
                "[AvailableStock] >= 0");

            table.HasCheckConstraint(
                "CK_Inventory_ReorderLevel",
                "[ReorderLevel] >= 0");
        });

        builder.HasKey(i => i.InventoryId);

        builder.HasIndex(i => i.ProductId)
            .IsUnique();

        builder.Property(i => i.ReorderLevel)
            .HasDefaultValue(10);

        builder.Property(i => i.LastUpdated)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne(i => i.Product)
            .WithOne(p => p.Inventory)
            .HasForeignKey<Inventory>(i => i.ProductId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
