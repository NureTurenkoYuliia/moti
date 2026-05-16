using DecisionSupportSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DecisionSupportSystem.Infrastructure.Data.Configurations;

public class ResultConfiguration : IEntityTypeConfiguration<Result>
{
    public void Configure(EntityTypeBuilder<Result> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Score)
            .IsRequired();

        builder.Property(x => x.Rank)
            .IsRequired();

        builder.Property(x => x.Method)
            .IsRequired();

        builder.HasOne(x => x.Alternative)
            .WithMany(x => x.Results)
            .HasForeignKey(x => x.AlternativeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Lpr)
            .WithMany(x => x.Results)
            .HasForeignKey(x => x.LprId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}