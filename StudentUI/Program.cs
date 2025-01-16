using Blazored.LocalStorage;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using MudBlazor.Services;
using StudentUI.Components;
using StudentUI.Service.Abstract;
using StudentUI.Service.Concrete;
using StudentUI.Utils;
using static StudentUI.Utils.ServerTokenHandler;

var builder = WebApplication.CreateBuilder(args);

var handler = new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
};

builder.Services.AddTransient<ServerTokenHandler>();

builder.Services.AddHttpClient("API", client =>
{
    client.BaseAddress = new Uri("http://localhost:7064/");
}).AddHttpMessageHandler<ServerTokenHandler>(); 


builder.Services.AddScoped<AuthenticationStateProvider, AuthStateProvider>();
builder.Services.AddScoped<AuthStateProvider>();
builder.Services.AddBlazoredLocalStorage();


builder.Services.AddScoped(sp =>
{
    var client = new HttpClient
    {
        BaseAddress = new Uri(builder.Configuration["/api"] ?? "http://localhost:5010/")
    };

    return client;
});

builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, AuthHandler>();
builder.Services.AddScoped<ITeacherService, TeacherService>();
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IStudentService, StudentService>();

builder.Services.AddHttpContextAccessor();

builder.Services.AddPrerenderingState();

builder.Services.AddAuthorizationCore(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("\"Admin\""));
    options.AddPolicy("TeacherOnly", policy => policy.RequireRole("\"Teacher\""));
    options.AddPolicy("StudentOnly", policy => policy.RequireRole("\"Student\""));
});

builder.Services.AddAuthenticationCore();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddMudServices();

builder.Services.AddTokenAuthenticationStateProvider();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStaticFiles();
app.UseHttpsRedirection();  
app.UseStaticFiles();  
app.UseAntiforgery();  

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
