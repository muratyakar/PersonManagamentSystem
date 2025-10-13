using FluentValidation;
using Microsoft.EntityFrameworkCore;
using SmsSettingsService.Data;
using SmsSettingsService.DTOs;
using SmsSettingsService.Mapping;
using SmsSettingsService.Middlewares;
using SmsSettingsService.Repositories;
using SmsSettingsService.Repositories.Interfaces;
using SmsSettingsService.Services;
using SmsSettingsService.Services.Interfaces;
using SmsSettingsService.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("SmsSettingsDb")));


builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddScoped<ISmsSettingService, SmsSettingService>();

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddScoped<IValidator<SmsSettingCreateDto>, SmsSettingCreateDtoValidator>();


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
app.UseGlobalExceptionHandler();
app.MapControllers();

app.Run();
