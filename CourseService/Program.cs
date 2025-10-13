using CourseService.Data;
using CourseService.Mappings;
using CourseService.Models;
using CourseService.Repositories;
using CourseService.Repositories.Interfaces;
using CourseService.Services;
using CourseService.Services.Interfaces;
using CourseService.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("CourseDb")));


builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddScoped(typeof(ICourseService), typeof(CoursesService));

builder.Services.AddScoped<ICourseRepository, CourseRepository>();

builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));

builder.Services.AddScoped<IValidator<CourseRequest>, CourseRequestValidator>();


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
