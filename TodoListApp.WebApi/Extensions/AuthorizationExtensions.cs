using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApi.Authorization.Constants;
using TodoListApp.WebApi.Authorization.Handlers;
using TodoListApp.WebApi.Authorization.Requirements;

namespace TodoListApp.WebApi.Extensions;

public static class AuthorizationExtensions
{
    public static void AddTodoListWebApiAuthorization(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        _ = services.AddAuthorization(options =>
        {
            // must be admin policy
            options.AddPolicy(Policies.MustBeAdmin, policy =>
            {
                _ = policy.AddRequirements(new MustBeAdminRequierement());
            });

            // must be owner of todo list
            options.AddPolicy(Policies.MustBeOwnerOfTodoList, policy =>
            {
                _ = policy.AddRequirements(new MustBeOwnerOfTodoListRequirement());
            });

            // must be owner of todo task
            options.AddPolicy(Policies.MustBeOwnerOfTodoTask, policy =>
            {
                _ = policy.AddRequirements(new MustBeOwnerOfTodoTaskRequirement());
            });

            // must be owner of todo task comment
            options.AddPolicy(Policies.MustBeOwnerOfTodoTaskComment, policy =>
            {
                _ = policy.AddRequirements(new MustBeOwnerOfTodoTaskCommentRequirement());
            });

            // must be editor of todo list
            options.AddPolicy(Policies.MustBeEditorOfTodoList, policy =>
            {
                _ = policy.AddRequirements(new MustBeEditorOfTodoListRequirement());
            });

            // must be editor of todo task
            options.AddPolicy(Policies.MustBeEditorOfTodoTask, policy =>
            {
                _ = policy.AddRequirements(new MustBeEditorOfTodoTaskRequirement());
            });

            // must be editor of todo task comment
            options.AddPolicy(Policies.MustBeEditorOfTodoTaskComment, policy =>
            {
                _ = policy.AddRequirements(new MustBeEditorOfTodoTaskCommentRequirement());
            });
        });

        _ = services.AddSingleton<IAuthorizationHandler, MustBeAdminHandler>();

        _ = services.AddSingleton<IAuthorizationHandler, MustBeOwnerOfTodoListHandler>();
        _ = services.AddSingleton<IAuthorizationHandler, MustBeOwnerOfTodoTaskHandler>();
        _ = services.AddSingleton<IAuthorizationHandler, MustBeOwnerOfTodoTaskCommentHandler>();

        _ = services.AddScoped<IAuthorizationHandler, MustBeEditorOfTodoListHandler>();
        _ = services.AddScoped<IAuthorizationHandler, MustBeEditorOfTodoTaskHandler>();
        _ = services.AddScoped<IAuthorizationHandler, MustBeEditorOfTodoTaskCommentHandler>();
    }

    public static async Task<bool> IsAuthorizedAnyForResource<TResource>(this IAuthorizationService authService, HttpContext httpContext, TResource resource, params string[] policiesWithResource)
        where TResource : class
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        var authorizationResults = policiesWithResource?.
            Select(p => authService.AuthorizeAsync(httpContext.User, resource, p).Result).
            ToList() ?? Enumerable.Empty<AuthorizationResult>().ToList();

        authorizationResults.Add(await authService.AuthorizeAsync(httpContext.User, Policies.MustBeAdmin));

        return authorizationResults.Any(r => r.Succeeded);
    }
}
