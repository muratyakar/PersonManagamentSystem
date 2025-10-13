using FluentValidation;
using InventoryService.Data;
using InventoryService.Mappings;
using InventoryService.Models.Requests;
using InventoryService.Repositories.Abstract;
using InventoryService.Repositories.Concrete;
using InventoryService.Services.Abstract;
using InventoryService.Services.Concrete;
using InventoryService.Validators;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<InventoryDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("EnvantersDb")));


builder.Services.AddScoped<IInventoryService, InventorysService>();

builder.Services.AddScoped<IValidator<InventoryCreateRequest>, InventoryCreateRequestValidator>();

builder.Services.AddAutoMapper(typeof(InventoryMappingProfile));


builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();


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
