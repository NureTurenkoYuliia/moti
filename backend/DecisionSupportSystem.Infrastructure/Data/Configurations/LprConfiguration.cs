using DecisionSupportSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DecisionSupportSystem.Infrastructure.Data.Configurations;

public class LprConfiguration : IEntityTypeConfiguration<Lpr>
{
    public void Configure(EntityTypeBuilder<Lpr> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Range)
            .IsRequired();
    }
}