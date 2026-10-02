var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient("StudentApi", client =>
{
    var address = builder.Configuration["StudentApi:BaseAddress"]
        ?? throw new InvalidOperationException("StudentApi:BaseAddress is not configured.");
    client.BaseAddress = new Uri(address);
});
builder.Services.AddScoped<StudentClient.Services.IStudentApiService, StudentClient.Services.StudentApiService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Student}/{action=Index}/{id?}");

app.Run();
