using KRT.Bank.Application.Interfaces;
using KRT.Bank.Application.Mappings;
using KRT.Bank.Application.Services;
using KRT.Bank.Infrastructure.Data;
using KRT.Bank.Infrastructure.Messaging;
using KRT.Bank.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, config) =>
{
    config.ReadFrom.Configuration(context.Configuration)
          .Enrich.FromLogContext()
          .WriteTo.Console()
          .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day);
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "KRT Bank API", Version = "v1" });
});

builder.Services.AddAutoMapper(typeof(AccountProfile));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var cacheSettings = builder.Configuration.GetSection("CacheSettings");
var useRedis = cacheSettings.GetValue<bool>("UseRedis");

if (useRedis)
{
    var redisConnectionString = builder.Configuration.GetConnectionString("Redis");
    if (!string.IsNullOrEmpty(redisConnectionString))
    {
        builder.Services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = redisConnectionString;
            options.InstanceName = cacheSettings.GetValue<string>("RedisInstanceName") ?? "KRTBank";
        });

        builder.Services.AddScoped<IAccountRepository>(provider =>
        {
            var repository = provider.GetRequiredService<AccountRepository>();
            var cache = provider.GetRequiredService<IDistributedCache>();
            var logger = provider.GetRequiredService<ILogger<CachedAccountRepository>>();
            return new CachedAccountRepository(repository, cache, logger);
        });

        Console.WriteLine("Cache configurado com REDIS para produção");
    }
    else
    {
        Console.WriteLine("Redis configurado mas sem connection string. Usando MemoryCache fallback.");
        useRedis = false;
    }
}

if (!useRedis)
{
    builder.Services.AddMemoryCache();

    builder.Services.AddScoped<IAccountRepository>(provider =>
    {
        var repository = provider.GetRequiredService<AccountRepository>();
        var cache = provider.GetRequiredService<IMemoryCache>();
        var logger = provider.GetRequiredService<ILogger<CachedAccountRepository>>();
        return new CachedAccountRepository(repository, cache, logger);
    });

    Console.WriteLine("Cache configurado com MEMORY para desenvolvimento");
}

builder.Services.AddScoped<AccountRepository>();

builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IEventPublisher, EventPublisher>();

var app = builder.Build();

if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Production"))
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "KRT Bank API V1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

//Para testes
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();
    SeedData.Initialize(context);
}

app.Run();