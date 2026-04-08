

using ServiceContracts;
using Services;
using Stock_Management_System;
using Stock_Management_System.ServiceContracts;
using Stock_Management_System.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
builder.Services.AddSingleton<IStocksService, StocksService>();
builder.Services.AddSingleton<IFinnhubService, FinnhubService>();
builder.Services.Configure<TradingOptions>(
    builder.Configuration.GetSection("TradingOptions")
);
var app = builder.Build();
app.UseStaticFiles();
app.MapControllers();

app.Run();
