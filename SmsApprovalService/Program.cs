using FluentValidation;
using Microsoft.EntityFrameworkCore;
using SmsApprovalService.Data;
using SmsApprovalService.Mappings;
using SmsApprovalService.Models;
using SmsApprovalService.Services;
using SmsApprovalService.Services.Interfaces;
using SmsApprovalService.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SmsApprovalDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("BelgeOnaySmsPersonelDb")));

builder.Services.AddScoped<ISmsApprovalService, SmsApprovalsService>();

builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

builder.Services.AddScoped < IValidator<SmsApprovalRequest>, SmsApprovalRequestValidator>();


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
