
using ECommerceManagementSystem.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceManagementSystem.API.Configurations;

public class OrderStatusHistoryConfiguration
    : IEntityTypeConfiguration<OrderStatusHistory>
{
    public void Configure(EntityTypeBuilder<OrderStatusHistory> builder)
    {
        builder.ToTable("OrderStatusHistories");

        builder.HasKey(h => h.HistoryId);

        builder.Property(h => h.PreviousStatus)
            .HasMaxLength(30);

        builder.Property(h => h.NewStatus)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(h => h.ChangedAt)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(h => h.Remarks)
            .HasMaxLength(500);

        builder.HasIndex(h => h.OrderId);

        builder.HasOne(h => h.Order)
            .WithMany(o => o.StatusHistory)
            .HasForeignKey(h => h.OrderId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
