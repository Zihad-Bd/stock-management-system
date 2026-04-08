

using Stock_Management_System.ServiceContracts;
using Stock_Management_System.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
builder.Services.AddScoped<IFinnhubService, FinnhubService>();
var app = builder.Build();
app.UseStaticFiles();
app.MapControllers();

app.Run();
