using Microsoft.EntityFrameworkCore;
using RegistrationPlatform.Data;



WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
string? localDbConnectionString = Environment.GetEnvironmentVariable("localRegistrationPlatformConnectionString");
string? prdDbConnectionString = Environment.GetEnvironmentVariable("prdRegistrationPlatformConnectionString");
string? connectionString = string.IsNullOrEmpty(prdDbConnectionString) ? localDbConnectionString : prdDbConnectionString;


// Add services to the container.

// Add anti-forgery services to the service container
//builder.Services.AddAntiforgery(options =>
//{
//    // Configure options, such as cookie name or header name
//    options.HeaderName = "X-CSRF-TOKEN";
//});

// Use SQL Server database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString, b => b.MigrationsAssembly("RegistrationPlatform.Data")));

builder.Services.AddControllers();


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

WebApplication app = builder.Build();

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
