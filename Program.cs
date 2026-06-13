using System_Design.CreationalPatterns.Factory.Implementation;
using System_Design.CreationalPatterns.Factory.Interfaces;
using System_Design.CreationalPatterns.Singleton.Implementation;
using System_Design.CreationalPatterns.Singleton.Interface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Singleton Registration
builder.Services.AddSingleton<ISingletonService, LoggerService>();

builder.Services.AddKeyedTransient<IVehicle, TwoWheeler>("bike");
builder.Services.AddKeyedTransient<IVehicle, FourWheeler>("car");

builder.Services.AddScoped<IVehicleFactory, VehicleFactory>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
