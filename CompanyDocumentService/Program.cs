using CompanyDocumentService.Data;
using CompanyDocumentService.Mapping;
using CompanyDocumentService.Models;
using CompanyDocumentService.Repositories;
using CompanyDocumentService.Services;
using CompanyDocumentService.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("FirmaBelgeDb")));


builder.Services.AddAutoMapper(typeof(CompanyDocumentProfile));

builder.Services.AddScoped<IValidator<CompanyDocumentRequest>, CompanyDocumentRequestValidator>();

builder.Services.AddScoped<ICompanyDocumentService, CompanyDocumentsService>();

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<ICompanyDocumentRepository, CompanyDocumentRepository>();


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
