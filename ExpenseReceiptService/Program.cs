using ExpenseReceiptService.Data;
using ExpenseReceiptService.Mapping;
using ExpenseReceiptService.Models.Requests;
using ExpenseReceiptService.Repositories;
using ExpenseReceiptService.Repositories.Interfaces;
using ExpenseReceiptService.Services;
using ExpenseReceiptService.Services.Interfaces;
using ExpenseReceiptService.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("FisDb")));


builder.Services.AddAutoMapper(typeof(ExpenseReceiptProfile));

builder.Services.AddScoped<IExpenseReceiptService, ExpenseReceiptsService>();

builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));

builder.Services.AddScoped<IExpenseReceiptRepository, ExpenseReceiptRepository>();

builder.Services.AddScoped<IValidator<ExpenseReceiptRequest>, ExpenseReceiptRequestValidator>();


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
