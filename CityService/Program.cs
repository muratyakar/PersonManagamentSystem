using CityService.Data;
using CityService.Mappings;
using CityService.Models;
using CityService.Repositories;
using CityService.Repositories.Interfaces;
using CityService.Services;
using CityService.Services.Interfaces;
using CityService.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("CitysDb")));


builder.Services.AddAutoMapper(typeof(CityProfile));

builder.Services.AddScoped<ICityService, CitysService>();

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddScoped<ICityRepository, CityRepository>();

builder.Services.AddScoped<IValidator<CityRequest>, CityRequestValidator>();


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
