using Application.Core.Ports;
using Application.Infrastructure.CacheService;
using Application.Infrastructure.Data;
using Application.Infrastructure.Data.Persistence;
using Application.Infrastructure.Messaging.Consumer;
using Application.Infrastructure.Messaging.Producer;
using Application.Service.Services;
using Application.Web.HostedService;
using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.



// Добавляем EF Core
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
    options.ConfigureWarnings(warnings => warnings.Throw());
});

builder.Services.AddControllers();

builder.Services.AddSingleton<DapperContext>();
builder.Services.AddTransient<IRepository, Repository>();
builder.Services.AddScoped<IService, ApplicationService>();
builder.Services.AddTransient<ApplicationCache>();

builder.Services.AddSingleton<IProducer<string, string>>(provider =>
{
    var config = new ProducerConfig
    {
        BootstrapServers = builder.Configuration["Kafka:BootstrapServers"]
    };
    return new ProducerBuilder<string, string>(config).Build();
});
builder.Services.AddSingleton<ApplicationProducer>();

builder.Services.AddScoped<ApplicationConsumer>();

builder.Services.AddSingleton<IHostedService>(provider =>
{
    var scopeFactory = provider.GetRequiredService<IServiceScopeFactory>();
    var lifeTime = provider.GetRequiredService<IHostApplicationLifetime>();

    return new ConsumerHostedService(scopeFactory, lifeTime);
});

builder.Services.AddMediatR(cfg => 
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly)
    .RegisterServicesFromAssembly(typeof(Application.Service.Handler.CreateApplicationCommandHandler).Assembly));
    
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
