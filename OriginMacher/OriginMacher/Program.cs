using Microsoft.EntityFrameworkCore;
using OrganMacher.Algorithms.Routing;
using OrganMacher.Data;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.



builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.UseInlineDefinitionsForEnums());

builder.Services.AddSingleton<UcsAlgorithm>();
builder.Services.AddSingleton<AStarAlgorithm>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Donors.Any())
    {
        db.Hospitals.AddRange(SeedData.Hospitals);
        db.Roads.AddRange(SeedData.Roads);
        db.Donors.AddRange(SeedData.Donors);
        db.Recipients.AddRange(SeedData.Recipients);
        db.SaveChanges();
    }
}
app.UseSwagger();
app.UseSwaggerUI();
// Configure the HTTP request pipeline.


app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthorization();

app.MapControllers();

app.Run();
