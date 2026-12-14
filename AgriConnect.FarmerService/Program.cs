using Microsoft.EntityFrameworkCore;
using AgriConnect.FarmerService.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
var connectionString = builder.Configuration.GetConnectionString("FarmerConnection");
builder.Services.AddDbContext<FarmerDbContext>(Options=> Options.UseSqlServer(connectionString));
builder.Services.AddDbContext<SupplierDbContext>(Options => Options.UseSqlServer(builder.Configuration.GetConnectionString("SupplierConnection")));
builder.Services.AddDbContext<OfficerDbContext>(Options => Options.UseSqlServer(builder.Configuration.GetConnectionString("OfficerConnection")));
builder.Services.AddDbContext<AdminDbContext>(Options => Options.UseSqlServer(builder.Configuration.GetConnectionString("AdminConnection")));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpeanApi();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    services.GetRequiredService<FarmerDbContext>().Database.Migrate();
    services.GetRequiredService<SupplierDbContext>().Database.Migrate();
    services.GetRequiredService<OfficerDbContext>().Database.Migrate();
    services.GetRequiredService<AdminDbContext>().Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseAuthorization();
app.UseCors();
app.MapControllers();


app.Run();
