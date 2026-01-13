using Task1Backend.Repositories;
using Task1Backend.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// RAM Code Store
builder.Services.AddSingleton<IVerificationCodeStore, InMemoryVerificationCodeStore>();

// User repo
builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();


// Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Swagger middleware
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
