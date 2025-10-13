using FluentValidation;
using InventoryAssignmentService.Data;
using InventoryAssignmentService.DTOs;
using InventoryAssignmentService.Mapping;
using InventoryAssignmentService.Repositories;
using InventoryAssignmentService.Repositories.Interfaces;
using InventoryAssignmentService.Services;
using InventoryAssignmentService.Services.Interfaces;
using InventoryAssignmentService.Validators;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("ZimmetEnvantersDb")));


builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddScoped<IInventoryAssignmentService, InventoryAssignmentsService>();

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddScoped<IValidator<InventoryAssignmentCreateDto>, InventoryAssignmentCreateDtoValidator>();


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
