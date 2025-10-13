using DocumentApprovalService.Data;
using DocumentApprovalService.Mappings;
using DocumentApprovalService.Models;
using DocumentApprovalService.Repositories;
using DocumentApprovalService.Services;
using DocumentApprovalService.Services.Interfaces;
using DocumentApprovalService.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DocumentApprovalDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("BelgeOnayPersonelDb")));

builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

builder.Services.AddScoped<IValidator<DocumentApprovalRequest>, DocumentApprovalRequestValidator>();
builder.Services.AddScoped<IDocumentApprovalRepository, DocumentApprovalRepository>();
builder.Services.AddScoped<IDocumentApprovalService, DocumentApprovalsService>();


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

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
