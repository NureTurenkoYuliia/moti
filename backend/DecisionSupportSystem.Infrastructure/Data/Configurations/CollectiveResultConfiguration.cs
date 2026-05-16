using DecisionSupportSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DecisionSupportSystem.Infrastructure.Data.Configurations;

public class CollectiveResultConfiguration : IEntityTypeConfiguration<CollectiveResult>
{
    public void Configure(EntityTypeBuilder<CollectiveResult> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Score)
            .IsRequired();

        builder.Property(x => x.Rank)
            .IsRequired();

        builder.Property(x => x.Method)
            .IsRequired();

        builder.HasOne(x => x.Alternative)
            .WithMany()
            .HasForeignKey(x => x.AlternativeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}