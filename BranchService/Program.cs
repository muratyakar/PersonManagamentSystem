using BranchService.Data;
using BranchService.Mapping;
using BranchService.Models;
using BranchService.Repositories;
using BranchService.Repositories.Interfaces;
using BranchService.Services;
using BranchService.Services.Interfaces;
using BranchService.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("BranchsDb")));


builder.Services.AddAutoMapper(typeof(BranchMapping));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddScoped<IBranchRepository, BranchRepository>();

builder.Services.AddScoped<IBranchService, BranchsService>();

builder.Services.AddScoped<IValidator<BranchRequest>, BranchRequestValidator>();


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
