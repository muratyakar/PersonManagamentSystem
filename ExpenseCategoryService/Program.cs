using ExpenseCategoryService.Data;
using ExpenseCategoryService.Mapping;
using ExpenseCategoryService.Models;
using ExpenseCategoryService.Repositories;
using ExpenseCategoryService.Repositories.Interfaces;
using ExpenseCategoryService.Services;
using ExpenseCategoryService.Services.Interfaces;
using ExpenseCategoryService.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("FisCategoryDb")));


builder.Services.AddAutoMapper(typeof(ExpenseCategoryMappingProfile));

builder.Services.AddScoped<IExpenseCategoryService, ExpenseCategorysService>();

builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));

builder.Services.AddScoped(typeof(IExpenseCategoryRepository), typeof(ExpenseCategoryRepository));

builder.Services.AddScoped<IValidator<ExpenseCategoryRequest>, ExpenseCategoryRequestValidator>();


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
