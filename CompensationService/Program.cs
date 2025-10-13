using CompensationService.Data;
using CompensationService.Mapping;
using CompensationService.Models;
using CompensationService.Repositories;
using CompensationService.Repositories.Abstract;
using CompensationService.Services;
using CompensationService.Services.Interfaces;
using CompensationService.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("PersonelTelafiDb")));

builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddScoped<ICompensationService, CompensationsService>();

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

builder.Services.AddScoped<ICompensationRepository, CompensationRepository>();

builder.Services.AddScoped<IValidator<CompensationRequest>, CompensationRequestValidator>();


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
