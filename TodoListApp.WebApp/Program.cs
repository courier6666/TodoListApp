using System.Text.Json.Serialization;
using System.Text.Json;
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
builder.Services.AddHttpClient("TodoListAppWebApi", client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetValue<string>("WebApiHostUrl"));
});

builder.Services.AddScoped<ITodoListWebApiService, TodoListWebApiService>();
builder.Services.AddScoped<ITodoTaskWebApiService, TodoTaskWebApiService>();
builder.Services.AddScoped<ITodoTaskStatusWebApiService, TodoTaskStatusWebApiService>();
builder.Services.AddScoped<ITodoTaskTagWebApiService, TodoTaskTagWebApiService>();
builder.Services.AddScoped<ITodoTaskSearchByTagWebApiService, TodoTaskSearchByTagWebApiService>();
builder.Services.AddScoped<ITodoTaskCommentWebApiService, TodoTaskCommentWebApiService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithRedirects("/Error/{0}");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "addNewTaskToTodoList",
    pattern: "TodoList/{id:long}/AddTodoTask",
    defaults: new { Controller = "TodoTask", Action = "AddTodoTask" });

app.MapDefaultControllerRoute();

app.Run();
