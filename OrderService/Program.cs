using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OrderService;
using OrderService.Config;
using OrderService.GraphQL.Mutations;
using OrderService.GraphQL.Queries;
using OrderService.Observability;
using OrderService.Services;
using RabbitMQ.Client;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true); 
var builder = WebApplication.CreateBuilder(args);
builder.AddOrderTelemetry();
builder.Services.AddControllers();

builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Serilog logging
builder.Configuration.AddJsonFile("appsettings.json")
                     .AddEnvironmentVariables();
SerilogConfig.ConfigureSerilog(builder);
// add cros 
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// add auto mapper 
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<AutoMapperConfig>();
});

// Register your service class
builder.Services.AddScoped<OrdersService>();
// add rabbitMq
builder.Services.AddSingleton<RabbitMQ.Client.IConnection>(sp =>
{
    var options = sp.GetRequiredService<IOptions<RabbitMqOptions>>().Value;
    var factory = new ConnectionFactory
    {
        HostName = options.HostName,
        Port = options.Port,
        UserName = options.UserName,
        Password = options.Password
    };

    return factory.CreateConnectionAsync().GetAwaiter().GetResult();
});
// Register HotChocolate GraphQL
builder.Services
    .AddGraphQLServer()
    .AddQueryType<OrderQuery>()
    .AddMutationType<OrderMutation>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapGraphQL(); 

app.Run();