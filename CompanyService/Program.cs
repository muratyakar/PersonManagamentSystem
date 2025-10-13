using CompanyService.Data;
using CompanyService.Mapping;
using CompanyService.Models.Requests;
using CompanyService.Repositories;
using CompanyService.Repositories.Abstract;
using CompanyService.Services;
using CompanyService.Services.Abstract;
using CompanyService.Validation;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("FirmsDb")));


builder.Services.AddAutoMapper(typeof(FirmMappingProfile));

builder.Services.AddScoped<IFirmService, FirmService>();

builder.Services.AddScoped(typeof(IFirmRepository), typeof(FirmRepository));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddScoped<IValidator<CreateFirmRequest>, FirmRequestValidator>();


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
