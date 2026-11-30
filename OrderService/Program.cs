using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OrderService;
using OrderService.Config;
using OrderService.Extensions;
using OrderService.GraphQL.Mutations;
using OrderService.GraphQL.Queries;
using OrderService.Observability;
using OrderService.Services;
using RabbitMQ.Client;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true); 
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Serilog logging
builder.Configuration.AddJsonFile("appsettings.json")
                     .AddEnvironmentVariables();
builder.AddOrderTelemetry();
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
//builder.Services.AddSingleton<RabbitMQ.Client.IConnection>(sp =>
//{
//    //var options = sp.GetRequiredService<IOptions<RabbitMqOptions>>().Value;
//    var factory = new ConnectionFactory
//    {
//        HostName = options.HostName,
//        Port = options.Port,
//        UserName = options.UserName,
//        Password = options.Password
//    };

//    return factory.CreateConnectionAsync().GetAwaiter().GetResult();
//});
builder.Logging.AddFilter("LuckyPennySoftware.AutoMapper.License", LogLevel.None);
// Register HotChocolate GraphQL
builder.Services
    .AddGraphQLServer()
    .AddQueryType<OrderQuery>()
    .AddMutationType<OrderMutation>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
var app = builder.Build();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapGraphQL(); 

app.Run();