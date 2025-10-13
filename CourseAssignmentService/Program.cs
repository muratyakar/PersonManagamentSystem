using CourseAssignmentService.Data;
using CourseAssignmentService.Repositories;
using CourseAssignmentService.Repositories.Interfaces;
using CourseAssignmentService.Services;
using CourseAssignmentService.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<CourseAssignmentDbContext>(options =>
       options.UseSqlServer(builder.Configuration.GetConnectionString("KursPersonelDb")));

builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());

builder.Services.AddScoped<ICourseAssignmentRepository, CourseAssignmentRepository>();
builder.Services.AddScoped<ICourseAssignmentService, CourseAssignmentsService>();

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
