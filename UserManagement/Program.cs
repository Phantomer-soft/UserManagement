using UserManagement.InterfaceImpelements;
using UserManagement.Interfaces;
using UserManagement.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IUserService, UserServiceImplement>();
builder.Services.AddScoped<IUser, UserImplement>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); // swagger paketlerini eklemeyi unutma diðer projelerde kullanýrken ***
    app.UseSwaggerUI();

    app.MapOpenApi();

}

app.UseAuthorization();

app.MapControllers();

app.Run();
