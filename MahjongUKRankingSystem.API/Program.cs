using Microsoft.EntityFrameworkCore;
using MahjongUKRankingSystem.DbModels;
using MahjongUKRankingSystem.Logic.Commands;

const string AllowMukrsFrontendsCorsPolicyName = "AllowMukrsFrontends";

var builder = WebApplication.CreateBuilder(args);

var connectionString =
    builder.Configuration.GetConnectionString("MukrsConnection")
        ?? throw new InvalidOperationException("Connection string not found.");

builder.Services.AddDbContext<MukrsContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddTransient<GetLatestRankingsDataCommand>();

builder.Services.AddControllers();

builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy(
        name: AllowMukrsFrontendsCorsPolicyName,
        policy =>
        {
            policy.WithOrigins(
                "https://20260210ukmatest.github.io",
                "https://ukma-mukrs.codeberg.page",
                "https://mukrs.ukmahjong.co.uk"
            );
        });
});

builder.Logging.AddConsole();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(AllowMukrsFrontendsCorsPolicyName);

app.MapControllers();

app.Run();
