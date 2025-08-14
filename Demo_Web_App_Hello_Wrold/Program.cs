var builder = WebApplication.CreateBuilder(args);

// Adding Mvc
builder.Services.AddControllersWithViews(); // Register MVC services
var app = builder.Build();
app.MapGet("/", () => "Hello World!");// Minimal API endpoint


// Adding MVC routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
// step 1: Run this template as it is
// step 2: Need to add MVC( html page)
// we will be adding MVC
// Create a Controller
//creating a View
// Running the application