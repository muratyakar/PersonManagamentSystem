using FluentValidation;
using Microsoft.EntityFrameworkCore;
using WorkScheduleService.Data;
using WorkScheduleService.Mapping;
using WorkScheduleService.Models;
using WorkScheduleService.Services;
using WorkScheduleService.Services.Interfaces;
using WorkScheduleService.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("CalismaTakvimiDb")));

builder.Services.AddAutoMapper(typeof(WorkScheduleProfile));

builder.Services.AddScoped<IWorkScheduleService, WorkSchedulesService>();

builder.Services.AddScoped<IValidator<WorkScheduleQueryRequest>, WorkScheduleQueryValidator>();

builder.Services.AddScoped<IValidator<WorkScheduleRequest>, WorkScheduleRequestValidator>();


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
