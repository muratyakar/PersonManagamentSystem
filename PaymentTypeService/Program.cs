using Microsoft.EntityFrameworkCore;
using PaymentTypeService.Data;
using PaymentTypeService.Mapping;
using PaymentTypeService.Repositories;
using PaymentTypeService.Repositories.Interfaces;
using PaymentTypeService.Services;
using PaymentTypeService.Services.Abstract;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PaymentDbContext>(options =>
         options.UseSqlServer(builder.Configuration.GetConnectionString("EkOdemeTursDb")));


builder.Services.AddAutoMapper(typeof(MappingProfile));


builder.Services.AddScoped<IExtraPaymentTypeService, ExtraPaymentTypesService>();

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));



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

app.UseCors();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
