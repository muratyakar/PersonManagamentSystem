using FluentValidation;
using KonturService.Data;
using KonturService.Mapping;
using KonturService.Models;
using KonturService.Repositories;
using KonturService.Repositories.Abstract;
using KonturService.Repositories.Concrete;
using KonturService.Services;
using KonturService.Services.Abstract;
using KonturService.Validators;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("KontursDb")));

builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddScoped<IKonturService, KontursService>();

builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));

builder.Services.AddScoped<KonturRepository>();

builder.Services.AddScoped<IValidator<KonturRequest>, KonturRequestValidator>();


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
