using InferenceAttackDemo.Data;
using InferenceAttackDemo.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add InMemory Database
builder.Services.AddDbContext<AppDbContext>(options =>
	options.UseInMemoryDatabase("ZamestnanciDb"));

// Register the Service
builder.Services.AddScoped<ZamestnanciService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment()) {
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}");

// In Program.cs, after building the WebApplication:
using (var scope = app.Services.CreateScope()) {
	var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
	AppDbContext.SeedData(context);
}

app.Run();
