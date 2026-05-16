using DecisionSupportSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DecisionSupportSystem.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Alternative> Alternatives { get; set; }
    public DbSet<Criterion> Criteria { get; set; }
    public DbSet<Lpr> Lprs { get; set; }
    public DbSet<Result> Results { get; set; }
    public DbSet<Vector> Vectors { get; set; }
    public DbSet<PairwiseComparison> PairwiseComparisons { get; set; }
    public DbSet<CollectiveResult> CollectiveResults { get; set; }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.HasDefaultSchema("DecisionSupportSystem");
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly,
            t => t.Namespace == "Infrastructure.Data.Configurations");
    }
}
