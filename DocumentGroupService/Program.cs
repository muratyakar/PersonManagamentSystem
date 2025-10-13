using DocumentGroupService.Data;
using DocumentGroupService.Models;
using DocumentGroupService.Services;
using DocumentGroupService.Services.Interfaces;
using DocumentGroupService.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DocumentGroupDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("BelgeGroupDb")));

builder.Services.AddScoped<IDocumentGroupService, DocumentGroupsService>();

builder.Services.AddScoped<IValidator<DocumentGroupRequest>, DocumentGroupRequestValidator>();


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
