using Serilog;
using Stadium.BusinessLayer;
using Stadium.BusinessLayer.Interfaces;
using Stadium.DataLayer;
using Stadium.DataLayer.Interfaces;


Log.Logger = new LoggerConfiguration()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddScoped<ICrowdDataService, CrowdDataService>();
builder.Services.AddScoped<ICrowdDataRepository, CrowdDataRepository>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<StadiumContext>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<StadiumContext>();
    context.Database.EnsureCreated();
    await context.RecreateCrowdDataTableAsync();
    await context.SeedCrowdDataAsync();
}

app.Run();
 
