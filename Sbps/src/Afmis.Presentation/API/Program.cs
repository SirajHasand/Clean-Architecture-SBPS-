using Afmis.Presentation.API.Controllers.commands;
using Afmis.Infrastructure.SharedKernel.DependencyInjection; // extension methods for persistence and shared kernel

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// persistence / infrastructure registrations
builder.Services.AddPersistence();
builder.Services.AddSharedKernel();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CreateCustomerCommand).Assembly));
var app = builder.Build();


app.UseAuthorization();

app.MapControllers();

app.Run();
