using Microsoft.EntityFrameworkCore;
using Inventario.DA;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=Inventario.db";
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// Habilitar Swagger UI en todos los entornos para facilitar pruebas
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Inventario API V1");
    // options.RoutePrefix = string.Empty; // descomentar para servir Swagger UI en la raíz
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
