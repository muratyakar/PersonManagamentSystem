using LeaveService.Business;
using LeaveService.Data;
using LeaveService.Filters;
using LeaveService.Mapping;
using LeaveService.Repositories;
using LeaveService.Services;
using LeaveService.Services.Abstract;
using LeaveService.Business;
using LeaveService.Services.RabbitMQ;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LeaveDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("IzinDb")));


builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var configuration = ConfigurationOptions.Parse("localhost:6379", true);
    return ConnectionMultiplexer.Connect(configuration);
});


builder.Services.AddAutoMapper(typeof(LeaveProfile));

builder.Services.AddScoped<ILeaveBusiness, LeaveBusiness>();
builder.Services.AddScoped<ILeaveRepository, LeaveRepository>();


builder.Services.AddScoped<IRedisCacheService, RedisCacheService>();

builder.Services.AddScoped<LeaveTypeBase, LeaveTypeService>();


builder.Services.AddScoped<JsonKeyValueFilter>();


builder.Services.AddSingleton<IRabbitMQConsumerService, RabbitMQConsumerService>();
builder.Services.AddScoped<PersonEventHandler>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

app.UseCors("AllowAll");


app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


app.Lifetime.ApplicationStarted.Register(() =>
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    
    try
    {
        var rabbitMQConsumer = app.Services.GetRequiredService<IRabbitMQConsumerService>();
        rabbitMQConsumer.StartConsuming();
        logger.LogInformation("RabbitMQ consumer started successfully in LeaveService");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to start RabbitMQ consumer in LeaveService. This might be due to RabbitMQ not running.");
        logger.LogInformation("LeaveService will continue to run without RabbitMQ consumer functionality.");
    }
});


app.Lifetime.ApplicationStopping.Register(() =>
{
    var rabbitMQConsumer = app.Services.GetRequiredService<IRabbitMQConsumerService>();
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    
    rabbitMQConsumer.StopConsuming();
    logger.LogInformation("RabbitMQ consumer stopped in LeaveService");
});

app.Run();
