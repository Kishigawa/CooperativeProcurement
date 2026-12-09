using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Services;
using CooperativeProcurement.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IPurchaseOrderRepository>(_ =>
    new JsonPurchaseOrderRepository(Path.Combine(builder.Environment.ContentRootPath, "App_Data")));
builder.Services.AddScoped<PurchaseOrderService>();

var app = builder.Build();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.MapControllers();
app.Run();
