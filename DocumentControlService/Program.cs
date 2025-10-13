using DocumentControlService.Data;
using DocumentControlService.Mapping;
using DocumentControlService.Services;
using DocumentControlService.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DocumentControlDbContext>(options =>
       options.UseSqlServer(builder.Configuration.GetConnectionString("BelgeKontrPersonelDb")));

builder.Services.AddAutoMapper(typeof(DocumentControlProfile));

builder.Services.AddScoped<IDocumentControlService, DocumentControlsService>();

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
