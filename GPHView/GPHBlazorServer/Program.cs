using GPHBlazorServer;
using GPHBlazorServer.Components;
using GPHBlazorServer.Services;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
	.AddInteractiveServerComponents();


builder.Services.AddScoped<HttpClient>(sp =>
	new HttpClient { BaseAddress = new Uri("https://localhost:7135/api/") });

builder.Services.AddScoped<APIClient>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<GphService>();
builder.Services.AddScoped<ProtectedLocalStorage>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Error", createScopeForErrors: true);
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>() 
	.AddInteractiveServerRenderMode();

app.Run();