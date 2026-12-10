using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Services;
using CooperativeProcurement.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, $"{typeof(Program).Assembly.GetName().Name}.xml")));
builder.Services.AddSingleton<IPurchaseOrderRepository>(_ =>
    new JsonPurchaseOrderRepository(Path.Combine(builder.Environment.ContentRootPath, "App_Data")));
builder.Services.AddScoped<PurchaseOrderService>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
await app.RunAsync().ConfigureAwait(false);
