using Microsoft.EntityFrameworkCore;
using PersonWorkScheduleService.Data;
using PersonWorkScheduleService.Mappings;
using PersonWorkScheduleService.Services;
using PersonWorkScheduleService.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<WorkScheduleDbContext>(options =>
       options.UseSqlServer(builder.Configuration.GetConnectionString("CalýsTakvPersonelDb")));

builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddScoped<IWorkScheduleService, WorkSchedulesService>();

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


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseCors("AllowAll");
app.MapControllers();

app.Run();
