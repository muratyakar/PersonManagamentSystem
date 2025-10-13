using LeaveEntitlementService.Data;
using LeaveEntitlementService.Services;
using LeaveEntitlementService.Services.Abstract;
using LeaveEntitlementService.Services.Helpers;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<LeaveEntitlementDbContext>(options =>
       options.UseSqlServer(builder.Configuration.GetConnectionString("IzinHakedisDb")));


builder.Services.AddHttpClient<IPersonServiceClient, PersonServiceClient>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7206/");
});


builder.Services.AddScoped<ILeaveEntitlementService, LeaveEntitlementServices>();
builder.Services.AddHttpClient<PersonServiceClient>();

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

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
