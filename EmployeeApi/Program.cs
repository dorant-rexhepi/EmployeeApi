using EmployeeApi.Data;
using EmployeeApi.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add DbContext - InMemory
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("EmployeeDb"));
var app = builder.Build();

// Seed initial data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Kontrollojmë nëse nuk ka të dhëna që mos të dyfishohen
    if (!context.Employees.Any())
    {
        context.Employees.AddRange(
            new Employee { FirstName = "John", LastName = "Doe", DateOfBirth = new DateOnly(1990, 1, 1), EducationLevel = "Bachelor" },
            new Employee { FirstName = "Jane", LastName = "Smith", DateOfBirth = new DateOnly(1985, 5, 23), EducationLevel = "Master" }
        );
        context.SaveChanges();
    }
}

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