using FirstCrudOperation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


/// here we need to register the ApplicationDbContext with the dependency injection container so that it can be used in our controllers and other services.



builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Db")));



builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


//middleware for authentication and authorization
app.UseAuthorization();

app.MapControllers();

app.Run();


//  what is program.cs file in ASP.NET Core?    

// The Program.cs file in ASP.NET Core is the entry point of the application.
// It contains the Main method, which is the starting point of the application.
// In this file, you typically configure and build the web host, set up services,
// and define the middleware pipeline for handling HTTP requests.
// The Program.cs file is essential for bootstrapping the application and is where you can customize the application's behavior before it starts running.