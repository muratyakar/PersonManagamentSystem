using FluentValidation;
using ForeignLanguageService.Data;
using ForeignLanguageService.Mapping;
using ForeignLanguageService.Models;
using ForeignLanguageService.Repositories;
using ForeignLanguageService.Repositories.Abstract;
using ForeignLanguageService.Services;
using ForeignLanguageService.Services.Abstract;
using ForeignLanguageService.Validators;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("ForeignLanguageDb")));

builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddScoped<IForeignLanguageService, ForeignLanguagesService>();

builder.Services.AddScoped<IForeignLanguageRepository, ForeignLanguageRepository>();

builder.Services.AddScoped<IValidator<ForeignLanguageRequest>, ForeignLanguageRequestValidator>();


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
