using MauiWeb.Hosting;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using MyApp;

// Only the net11.0 target compiles this file: it is the website's entry point.
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapMauiWeb(() => MauiProgram.CreateMauiApp(b => b.UseMauiWeb()), options =>
{
    options.Title = "MyApp";
    // Browser tabs and search results show "About · MyApp"; the app's own tabs keep "About".
    options.TitleFormat = "{0} · MyApp";
    // Free on localhost and private hosts. A public domain reads its key from configuration
    // (user secrets or the MAUIWEB_LICENSE_KEY environment variable).
    options.LicenseKey = builder.Configuration["MauiWeb:LicenseKey"];
});

app.Run();
