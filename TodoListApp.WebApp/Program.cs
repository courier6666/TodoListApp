using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApp.Data;
using TodoListApp.WebApp.Identity;
using TodoListApp.WebApp.Middleware;
using TodoListApp.WebApp.Services;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.Extensions;
using System.Net;
using System.Net.Http.Headers;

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
    var apiUri = builder.Configuration.GetValue<string>("WebApiHostUrl");
    client.BaseAddress = new Uri(apiUri!);

    if (httpContext?.User?.Identity?.IsAuthenticated ?? false && string.IsNullOrEmpty(httpContext.Request.Cookies["jwt"]))
    {
        var token = httpContext.Request.Cookies["jwt"];
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }
});

builder.Services.AddDbContext<TodoListAppUserDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("TodoListAppUsers")));

builder.Services.AddIdentity<AppUser, IdentityRole<long>>().AddEntityFrameworkStores<TodoListAppUserDbContext>();

builder.Services.AddScoped<JwtHandler>();
builder.Services.AddScoped<ITodoListWebApiService, TodoListWebApiService>();
builder.Services.AddScoped<ITodoTaskWebApiService, TodoTaskWebApiService>();
builder.Services.AddScoped<ITodoTaskStatusWebApiService, TodoTaskStatusWebApiService>();
builder.Services.AddScoped<ITodoTaskTagWebApiService, TodoTaskTagWebApiService>();
builder.Services.AddScoped<ITodoTaskSearchByTagWebApiService, TodoTaskSearchByTagWebApiService>();
builder.Services.AddScoped<ITodoTaskCommentWebApiService, TodoTaskCommentWebApiService>();
builder.Services.AddJwtTokenServices(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    _ = app.UseExceptionHandler("/Home/Error");

    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    _ = app.UseHsts();
}

app.UseStatusCodePagesWithRedirects("/Error/{0}");

app.UseStatusCodePages(async context =>
{
    var response = context.HttpContext.Response;
    if (response.StatusCode == (int)HttpStatusCode.Unauthorized ||
        response.StatusCode == (int)HttpStatusCode.Forbidden)
    {
        response.Redirect("Account/SignIn");
    }
});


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
