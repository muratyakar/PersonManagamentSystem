using FluentValidation;
using Microsoft.EntityFrameworkCore;
using SmsDetailService.Data;
using SmsDetailService.Mapping;
using SmsDetailService.Models;
using SmsDetailService.Repositories.Implementations;
using SmsDetailService.Repositories.Interfaces;
using SmsDetailService.Services.Implementations;
using SmsDetailService.Services.Interfaces;
using SmsDetailService.Validators;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<SmsDetailDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("SmsDetailPersonelDb")));

builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

builder.Services.AddScoped<ISmsDetailRepository, SmsDetailRepository>();
builder.Services.AddScoped<ISmsDetailService, SmsDetailsService>();

builder.Services.AddScoped<IValidator<SmsDetailRequest>, SmsDetailRequestValidator>();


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

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
