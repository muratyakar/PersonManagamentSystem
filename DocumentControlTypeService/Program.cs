using DocumentControlTypeService.Data;
using DocumentControlTypeService.Mappings;
using DocumentControlTypeService.Models;
using DocumentControlTypeService.Services;
using DocumentControlTypeService.Services.Interfaces;
using DocumentControlTypeService.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("BelgeControlTypeDb")));

builder.Services.AddScoped<IDocumentControlTypeService, DocumentControlTypesService>();

builder.Services.AddAutoMapper(typeof(DocumentControlTypeProfile));

builder.Services.AddScoped<IValidator<DocumentControlTypeRequest>, DocumentControlTypeRequestValidator>();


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
