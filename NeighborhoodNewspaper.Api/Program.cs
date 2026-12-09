using Microsoft.EntityFrameworkCore;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IAdSizeRepository, AdSizeRepository>();
builder.Services.AddScoped<IPlacementRepository, PlacementRepository>();
builder.Services.AddScoped<IPriceRateRepository, PriceRateRepository>();
builder.Services.AddScoped<IIssueRepository, IssueRepository>();
builder.Services.AddScoped<IIssuePlacementRepository, IssuePlacementRepository>();
builder.Services.AddScoped<IBillingDocumentRepository, BillingDocumentRepository>();
builder.Services.AddScoped<IBillingLineRepository, BillingLineRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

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
