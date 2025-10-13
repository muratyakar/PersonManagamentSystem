using CompanyUserService.Data;
using CompanyUserService.DTOs;
using CompanyUserService.Middlewares;
using CompanyUserService.Profiles;
using CompanyUserService.Repositories.Implementations;
using CompanyUserService.Repositories.Interfaces;
using CompanyUserService.Services.Implementations;
using CompanyUserService.Services.Interfaces;
using CompanyUserService.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("FirmaUsersDb")));

builder.Services.AddScoped<IValidator<CompanyUserCreateDto>, CompanyUserCreateDtoValidator>();

builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddScoped<ICompanyUserService, CompanyUsersService>();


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
