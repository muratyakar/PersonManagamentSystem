using FluentValidation;
using InventoryUnit.Data;
using InventoryUnit.Mapping;
using InventoryUnit.Models;
using InventoryUnit.Repositories.Abstract;
using InventoryUnit.Repositories.Concrete;
using InventoryUnit.Services.Abstract;
using InventoryUnit.Services.Concrete;
using InventoryUnit.Validators;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("EnvanterBirimsDb")));


builder.Services.AddScoped<IInventoryUnitService, InventoryUnitsService>();

builder.Services.AddScoped(typeof(IInventoryUnitRepository), typeof(InventoryUnitRepository));

builder.Services.AddScoped<IValidator<InventoryUnitRequest>, InventoryUnitRequestValidator>();

builder.Services.AddAutoMapper(typeof(MappingProfile));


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
