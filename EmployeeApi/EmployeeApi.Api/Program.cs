using EmployeeApi.Api.Middleware;
using EmployeeApi.Application;
using EmployeeApi.Application.Behaviors;
using EmployeeApi.Application.Commands;
using EmployeeApi.Application.Validators;
using EmployeeApi.Infrastructure;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddCors(options => options.AddPolicy("AngularLocal", policy => policy
    .WithOrigins("http://localhost:4200")
    .WithMethods("GET", "POST", "PUT", "DELETE")
    .WithHeaders("Content-Type")));

var database = Path.Combine(builder.Environment.ContentRootPath, "employees.db");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(
    new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder { DataSource = database }.ToString()));
builder.Services.AddScoped<IEmployeeStore>(sp => sp.GetRequiredService<AppDbContext>());

builder.Services.AddScoped<IValidator<CreateEmployee>, CreateEmployeeValidator>();
builder.Services.AddScoped<IValidator<UpdateEmployee>, UpdateEmployeeValidator>();
builder.Services.AddMediatR(options =>
{
    options.RegisterServicesFromAssemblyContaining<CreateEmployee>();
    options.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

var app = builder.Build();
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseExceptionHandler();
app.UseRouting();
app.UseCors("AngularLocal");
app.UseMiddleware<ValidationExceptionMiddleware>();
app.MapControllers();
app.Run();
