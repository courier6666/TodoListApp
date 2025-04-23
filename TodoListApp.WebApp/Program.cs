using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApp.Data;
using TodoListApp.WebApp.Extensions;
using TodoListApp.WebApp.Identity;
using TodoListApp.WebApp.Options;
using TodoListApp.WebApp.Services;
using TodoListApp.WebApp.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddHttpClient("TodoListAppWebApi", (services, client) =>
{
    var httpContext = services.GetService<IHttpContextAccessor>()?.HttpContext ?? null;

    // example of api url - https://localhost:{port}/api/
    var apiUri = builder.Configuration.GetValue<string>("WebApiHostUrl");
    client.BaseAddress = new Uri(apiUri!);

    if (httpContext?.User?.Identity?.IsAuthenticated ?? false)
    {
        var token = httpContext.Request.Cookies["jwt"];
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }
});

builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

var connectiongString = builder.Configuration.GetConnectionString("TodoListAppUsers");

if (connectiongString == null)
{
    throw new InvalidOperationException("Failed to load connectionc string!");
}

builder.Services.AddDbContext<TodoListAppUserDbContext>(options => options.UseSqlServer(connectiongString));

builder.Services.AddIdentity<AppUser, IdentityRole<long>>().
    AddEntityFrameworkStores<TodoListAppUserDbContext>().
    AddDefaultTokenProviders();

builder.Services.AddScoped<JwtHandler>();
builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddScoped<ITodoListWebApiService, TodoListWebApiService>();
builder.Services.AddScoped<ITodoTaskWebApiService, TodoTaskWebApiService>();
builder.Services.AddScoped<ITodoTaskStatusWebApiService, TodoTaskStatusWebApiService>();
builder.Services.AddScoped<ITodoTaskTagWebApiService, TodoTaskTagWebApiService>();
builder.Services.AddScoped<ITodoTaskSearchByTagWebApiService, TodoTaskSearchByTagWebApiService>();
builder.Services.AddScoped<ITodoTaskCommentWebApiService, TodoTaskCommentWebApiService>();
builder.Services.AddJwtTokenServices(builder.Configuration);
builder.Services.AddTodoListWebAppAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    _ = app.UseHsts();
}

_ = app.UseExceptionHandler("/Error/500");

app.UseStatusCodePagesWithRedirects("/Error/{0}");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "addNewTaskToTodoList",
    pattern: "TodoList/{id:long}/AddTodoTask",
    defaults: new { Controller = "TodoTask", Action = "AddTodoTask" });

app.MapDefaultControllerRoute();

await SeedRoles.SeedRolesAsync(app);

await app.RunAsync();
