using DecisionSupportSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DecisionSupportSystem.Infrastructure.Data.Configurations;

public class PairwiseComparisonConfiguration : IEntityTypeConfiguration<PairwiseComparison>
{
    public void Configure(EntityTypeBuilder<PairwiseComparison> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Score1)
            .IsRequired();

        builder.Property(x => x.Score2)
            .IsRequired();

        builder.Property(x => x.Result)
            .IsRequired();

        builder.HasOne(x => x.Alternative1)
            .WithMany()
            .HasForeignKey(x => x.Alternative1Id);

        builder.HasOne(x => x.Alternative2)
            .WithMany()
            .HasForeignKey(x => x.Alternative2Id);

        builder.HasOne(x => x.Lpr)
            .WithMany()
            .HasForeignKey(x => x.LprId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}