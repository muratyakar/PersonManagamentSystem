using FluentValidation;
using ManagerUnitService.Data;
using ManagerUnitService.DTOs;
using ManagerUnitService.Mapping;
using ManagerUnitService.Repositories;
using ManagerUnitService.Repositories.Interfaces;
using ManagerUnitService.Services;
using ManagerUnitService.Services.Interfaces;
using ManagerUnitService.Validators;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("ManagerUnitsDb")));


builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddScoped<IManagerUnitService, ManagerUnitsService>();

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddScoped<IValidator<ManagerUnitCreateDto>, ManagerUnitCreateDtoValidator>();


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
