using FluentValidation;
using Microsoft.EntityFrameworkCore;
using SmsService.Data;
using SmsService.Mapping;
using SmsService.Models;
using SmsService.Repositories;
using SmsService.Repositories.Interfaces;
using SmsService.Services;
using SmsService.Services.Interfaces;
using SmsService.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("SmsDb")));

builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddScoped<ISmsService, SmssService>();

builder.Services.AddScoped<ISmsRepository, SmsRepository>();

builder.Services.AddScoped<IValidator<SmsRequest>, SmsRequestValidator>();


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
