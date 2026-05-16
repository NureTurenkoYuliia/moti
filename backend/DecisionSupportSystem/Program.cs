using DecisionSupportSystem.Application.Abstractions;
using DecisionSupportSystem.Application.Commands.GenerateResult;
using DecisionSupportSystem.Infrastructure.Data;
using DecisionSupportSystem.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173", "https://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
           options.UseSqlServer(connectionString, b => b.MigrationsAssembly("Infrastructure")));

builder.Services.AddScoped<IAlternativeRepository, AlternativeRepository>();
builder.Services.AddScoped<ICriterionRepository, CriterionRepository>();
builder.Services.AddScoped<IVectorRepository, VectorRepository>();
builder.Services.AddScoped<ILprRepository, LprRepository>();
builder.Services.AddScoped<IResultRepository, ResultRepository>();
builder.Services.AddScoped<IPairwiseComparisonRepository, PairwiseComparisonRepository>();
builder.Services.AddScoped<ICollectiveResultRepository, CollectiveResultRepository>();

builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(GenerateResultCommand).Assembly);
});


var app = builder.Build();

app.UseCors("AllowAllOrigins");
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
