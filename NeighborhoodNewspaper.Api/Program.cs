using Microsoft.EntityFrameworkCore;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.BLL.Storage;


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


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException(
        "Missing connection string. Set the ConnectionStrings__DefaultConnection environment variable.");

builder.Services.AddDbContext<MyDbContext>(options => options.UseSqlServer(connectionString));// ----- Part A: Services -----
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICustomerProfileService, CustomerProfileService>();
builder.Services.AddScoped<IAdService, AdService>();
builder.Services.AddScoped<IAdStatusHistoryService, AdStatusHistoryService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IThreadService, ThreadService>();
builder.Services.AddScoped<IMessageService, MessageService>();
// ----- Part B: Services -----
builder.Services.AddScoped<IAdSizeService, AdSizeService>();
builder.Services.AddScoped<IPlacementService, PlacementService>();
builder.Services.AddScoped<IPriceRateService, PriceRateService>();
builder.Services.AddScoped<IIssueService, IssueService>();
builder.Services.AddScoped<IIssuePlacementService, IssuePlacementService>();
builder.Services.AddScoped<IBillingDocumentService, BillingDocumentService>();
builder.Services.AddScoped<IBillingLineService, BillingLineService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

// ----- AutoMapper -----
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<NeighborhoodNewspaper.BLL.Mapping.PartAProfile>();
    cfg.AddProfile<NeighborhoodNewspaper.BLL.Mapping.PartBProfile>();
});



builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAdRepository, AdRepository>();
builder.Services.AddScoped<IFileRepository, FileRepository>();
builder.Services.AddScoped<IThreadRepository, ThreadRepository>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<ICustomerProfileRepository, CustomerProfileRepository>();
builder.Services.AddScoped<IAdStatusHistoryRepository, AdStatusHistoryRepository>();

// ----- File storage: מקומי היום. במעבר לענן מחליפים רק את הרישום של IFileStorage -----
var storageRoot = builder.Configuration["Storage:RootPath"];
if (string.IsNullOrWhiteSpace(storageRoot))
    storageRoot = Path.Combine(builder.Environment.ContentRootPath, "Uploads");

builder.Services.AddSingleton(new FileStorageOptions { RootPath = storageRoot });
builder.Services.AddSingleton<IFileStorage, LocalFileStorage>();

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
