using DecisionSupportSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DecisionSupportSystem.Infrastructure.Data.Configurations;

public class VectorConfiguration : IEntityTypeConfiguration<Vector>
{
    public void Configure(EntityTypeBuilder<Vector> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Value)
            .IsRequired();

        builder.HasOne(x => x.Alternative)
            .WithMany(x => x.Vectors)
            .HasForeignKey(x => x.AlternativeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Criterion)
            .WithMany(x => x.Vectors)
            .HasForeignKey(x => x.CriterionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}