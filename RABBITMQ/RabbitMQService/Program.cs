using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using RabbitMQService.Configuration;
using RabbitMQService.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.Configure<RabbitMQSettings>(
    builder.Configuration.GetSection("RabbitMQ"));


builder.Services.AddSingleton<IRabbitMQService, RabbitMQsService>();
builder.Services.AddScoped<IEventProcessorService, EventProcessorService>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


app.Lifetime.ApplicationStarted.Register(() =>
{
    var rabbitMQService = app.Services.GetRequiredService<IRabbitMQService>();
    var settings = app.Services.GetRequiredService<IOptions<RabbitMQSettings>>();
    var logger = app.Services.GetRequiredService<ILogger<Program>>();

    rabbitMQService.StartConsuming(settings.Value.PersonEventsQueue, async (message) =>
    {
        using var scope = app.Services.CreateScope();
        var eventProcessorService = scope.ServiceProvider.GetRequiredService<IEventProcessorService>();

        try
        {
            await eventProcessorService.ProcessPersonEventAsync(message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while processing message inside scoped consumer.");
            throw;
        }
    });

    logger.LogInformation("RabbitMQ consumer started successfully");
});


app.Lifetime.ApplicationStopping.Register(() =>
{
    var rabbitMQService = app.Services.GetRequiredService<IRabbitMQService>();
    rabbitMQService.StopConsuming();
    
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("RabbitMQ consumer stopped");
});

app.Run();
