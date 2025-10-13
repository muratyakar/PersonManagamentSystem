using FcmTokenService.Data;
using FcmTokenService.Mappings;
using FcmTokenService.Models;
using FcmTokenService.Repositories;
using FcmTokenService.Services;
using FcmTokenService.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<FcmTokenDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("FcmTokenPersonelDb")));

builder.Services.AddAutoMapper(typeof(FcmTokenMapping));

builder.Services.AddScoped<IFcmTokenService, FcmTokensService>();
builder.Services.AddScoped<IFcmTokenRepository, FcmTokenRepository>();

builder.Services.AddScoped<IValidator<FcmTokenRequest>, FcmTokenRequestValidator>();


builder.Services.AddControllers();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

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
