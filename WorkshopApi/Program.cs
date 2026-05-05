using Microsoft.EntityFrameworkCore;
using WorkshopApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Serviços
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

// CORS
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAngular", b =>
        b.WithOrigins("http://localhost:4200")
         .AllowAnyMethod()
         .AllowAnyHeader());
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();//

// IMPORTANTE: antes dos controllers
app.UseCors("AllowAngular");

// Mapear controllers
app.MapControllers();

app.Run();