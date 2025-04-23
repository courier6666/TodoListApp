using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using TodoListApp.WebApp.Authorization.Constants;
using TodoListApp.WebApp.Authorization.Handlers;
using TodoListApp.WebApp.Authorization.Requirements;

namespace TodoListApp.WebApp.Extensions;

/// <summary>
/// Provides extension methods to configure authorization policies and handlers for the TodoList web application.
/// </summary>
public static class AuthorizationExtensions
{
    /// <summary>
    /// Adds and configures custom authorization policies and their respective handlers for the TodoList web application.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> used to register services.</param>
    public static void AddTodoListWebAppAuthorization(this IServiceCollection services)
    {
        ValidateNotNull(services);

        _ = services.AddAuthorization(options =>
        {
            // Admin policy
            options.AddPolicy(Policies.MustBeAdmin, policy =>
            {
                _ = policy.AddRequirements(new MustBeAdminRequirement());
            });

            // Owner policies
            options.AddPolicy(Policies.MustBeOwnerOfTodoList, policy =>
            {
                _ = policy.AddRequirements(new MustBeOwnerOfTodoListRequirement());
            });

            options.AddPolicy(Policies.MustBeOwnerOfTodoTask, policy =>
            {
                _ = policy.AddRequirements(new MustBeOwnerOfTodoTaskRequirement());
            });

            options.AddPolicy(Policies.MustBeOwnerOfTodoTaskComment, policy =>
            {
                _ = policy.AddRequirements(new MustBeOwnerOfTodoTaskCommentRequirement());
            });

            // Editor policies
            options.AddPolicy(Policies.MustBeEditorOfTodoList, policy =>
            {
                _ = policy.AddRequirements(new MustBeEditorOfTodoListRequirement());
            });

            options.AddPolicy(Policies.MustBeEditorOfTodoTask, policy =>
            {
                _ = policy.AddRequirements(new MustBeEditorOfTodoTaskRequirement());
            });

            options.AddPolicy(Policies.MustBeEditorOfTodoTaskComment, policy =>
            {
                _ = policy.AddRequirements(new MustBeEditorOfTodoTaskCommentRequirement());
            });
        });

        // Register authorization handlers
        _ = services.AddSingleton<IAuthorizationHandler, MustBeAdminHandler>();

        _ = services.AddSingleton<IAuthorizationHandler, MustBeOwnerOfTodoListHandler>();
        _ = services.AddSingleton<IAuthorizationHandler, MustBeOwnerOfTodoTaskHandler>();
        _ = services.AddSingleton<IAuthorizationHandler, MustBeOwnerOfTodoTaskCommentHandler>();

        _ = services.AddScoped<IAuthorizationHandler, MustBeEditorOfTodoListHandler>();
        _ = services.AddScoped<IAuthorizationHandler, MustBeEditorOfTodoTaskHandler>();
        _ = services.AddScoped<IAuthorizationHandler, MustBeEditorOfTodoTaskCommentHandler>();
    }

    /// <summary>
    /// Checks whether the current user is authorized for any of the specified policies for a given resource.
    /// </summary>
    /// <typeparam name="TResource">The type of the resource being authorized.</typeparam>
    /// <param name="authService">The authorization service instance.</param>
    /// <param name="httpContext">The current HTTP context.</param>
    /// <param name="resource">The resource to evaluate authorization against.</param>
    /// <param name="policiesWithResource">An array of policy names to evaluate.</param>
    /// <returns>True if the user is authorized for any of the specified policies or is an admin; otherwise, false.</returns>
    public static async Task<bool> IsAuthorizedAnyForResource<TResource>(
        this IAuthorizationService authService,
        HttpContext httpContext,
        TResource resource,
        params string[] policiesWithResource)
        where TResource : class
    {
        ValidateNotNull(httpContext);

        var authorizationResults = policiesWithResource?
            .Select(p => authService.AuthorizeAsync(httpContext.User, resource, p).Result)
            .ToList() ?? Enumerable.Empty<AuthorizationResult>().ToList();

        // Always check admin policy last
        authorizationResults.Add(await authService.AuthorizeAsync(httpContext.User, Policies.MustBeAdmin));

        return authorizationResults.Any(r => r.Succeeded);
    }

    private static void ValidateNotNull<T>(T? value)
    {
        ArgumentNullException.ThrowIfNull(value);
    }
}
