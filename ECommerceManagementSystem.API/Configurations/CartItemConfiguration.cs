
using ECommerceManagementSystem.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceManagementSystem.API.Configurations;

public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.ToTable("CartItems", table =>
        {
            table.HasCheckConstraint(
                "CK_CartItems_Quantity",
                "[Quantity] > 0");
        });

        builder.HasKey(ci => ci.CartItemId);

        builder.Property(ci => ci.AddedAt)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(ci => new { ci.CartId, ci.ProductId })
            .IsUnique();

        builder.HasIndex(ci => ci.ProductId);

        builder.HasOne(ci => ci.Cart)
            .WithMany(c => c.CartItems)
            .HasForeignKey(ci => ci.CartId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(ci => ci.Product)
            .WithMany(p => p.CartItems)
            .HasForeignKey(ci => ci.ProductId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
