using MunicipalServicesMvc.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 1) Services (before Build)
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IIssueRepository>(sp =>
{
    var env = sp.GetRequiredService<IWebHostEnvironment>();
    return new JsonIssueRepository(env);
});

var app = builder.Build();

// 2) Middleware pipeline (after Build)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// If you prefer the older pattern, you could use: app.UseStaticFiles();
// But since you're on .NET 9 template, MapStaticAssets/WithStaticAssets is fine.
app.UseRouting();

// Remove if you’re not using authentication/authorization
// app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
   .WithStaticAssets();

app.Run();