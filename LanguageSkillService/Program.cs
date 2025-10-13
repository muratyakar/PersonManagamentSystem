using LanguageSkillService.Data;
using LanguageSkillService.Repositories;
using LanguageSkillService.Repositories.Interfaces;
using LanguageSkillService.Repositories.Interfaces.Base;
using LanguageSkillService.Services;
using LanguageSkillService.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<LanguageSkillDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("YBPersonelDb")));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<ILanguageSkillRepository, LanguageSkillRepository>();
builder.Services.AddScoped<ILanguageSkillService, LanguageSkillsService>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});


var app = builder.Build();

app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
