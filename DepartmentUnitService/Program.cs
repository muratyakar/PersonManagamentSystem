using DepartmentUnitService.Data;
using DepartmentUnitService.Extensions;
using DepartmentUnitService.Mapping;
using DepartmentUnitService.Models;
using DepartmentUnitService.Services;
using DepartmentUnitService.Services.Interfaces;
using DepartmentUnitService.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();


builder.Services.AddDbContext<DepartmentUnitDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("DepartBolumBirimDb")));


builder.Services.AddAutoMapper(typeof(DepartmentUnitProfile));


builder.Services.AddScoped<IDepartmentUnitService, DepartmentUnitsService>();

builder.Services.AddScoped<IValidator<DepartmentUnitRequest>, DepartmentUnitRequestValidator>();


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

app.UseGlobalExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
