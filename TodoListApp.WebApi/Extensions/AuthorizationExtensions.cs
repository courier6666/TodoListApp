using System.Net.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using TodoListApp.WebApi.Authorization.Constants;
using TodoListApp.WebApi.Authorization.Handlers;
using TodoListApp.WebApi.Authorization.Requirements;

namespace TodoListApp.WebApi.Extensions
{
    /// <summary>
    /// Extension methods to configure authorization services for the application.
    /// </summary>
    public static class AuthorizationExtensions
    {
        /// <summary>
        /// Adds the authorization policies and handlers for the TodoListWebApi to the service collection.
        /// This method configures policies that enforce user roles and permissions related to to-do lists, tasks, and comments.
        /// </summary>
        /// <param name="services">The <see cref="IServiceCollection"/> to which the services should be added.</param>
        public static void AddTodoListWebApiAuthorization(this IServiceCollection services)
        {
            ValidateNotNull(services);

            _ = services.AddAuthorization(options =>
            {
                // must be admin policy
                options.AddPolicy(Policies.MustBeAdmin, policy =>
                {
                    _ = policy.AddRequirements(new MustBeAdminRequirement());
                });

                // must be owner of to-do list
                options.AddPolicy(Policies.MustBeOwnerOfTodoList, policy =>
                {
                    _ = policy.AddRequirements(new MustBeOwnerOfTodoListRequirement());
                });

                // must be owner of to-do task
                options.AddPolicy(Policies.MustBeOwnerOfTodoTask, policy =>
                {
                    _ = policy.AddRequirements(new MustBeOwnerOfTodoTaskRequirement());
                });

                // must be owner of to-do task comment
                options.AddPolicy(Policies.MustBeOwnerOfTodoTaskComment, policy =>
                {
                    _ = policy.AddRequirements(new MustBeOwnerOfTodoTaskCommentRequirement());
                });

                // must be editor of to-do list
                options.AddPolicy(Policies.MustBeEditorOfTodoList, policy =>
                {
                    _ = policy.AddRequirements(new MustBeEditorOfTodoListRequirement());
                });

                // must be editor of to-do task
                options.AddPolicy(Policies.MustBeEditorOfTodoTask, policy =>
                {
                    _ = policy.AddRequirements(new MustBeEditorOfTodoTaskRequirement());
                });

                // must be editor of to-do task comment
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

        /// <summary>
        /// Checks if the current user is authorized for any of the provided policies for a given resource.
        /// This method evaluates whether the user has sufficient permissions based on one or more policies.
        /// </summary>
        /// <typeparam name="TResource">The type of the resource to which the policies are applied.</typeparam>
        /// <param name="authService">The <see cref="IAuthorizationService"/> used to check the authorization.</param>
        /// <param name="httpContext">The <see cref="HttpContext"/> of the current request.</param>
        /// <param name="resource">The resource that the policies are applied to.</param>
        /// <param name="policiesWithResource">The policies that are associated with the resource.</param>
        /// <returns>A <see cref="Task"/> that represents the result of the authorization check. It returns true if the user is authorized for any of the provided policies.</returns>
        public static async Task<bool> IsAuthorizedAnyForResource<TResource>(this IAuthorizationService authService, HttpContext httpContext, TResource resource, params string[] policiesWithResource)
            where TResource : class
        {
            ValidateNotNull(httpContext);

            var authorizationResults = policiesWithResource?
                .Select(p => authService.AuthorizeAsync(httpContext.User, resource, p).Result)
                .ToList() ?? Enumerable.Empty<AuthorizationResult>().ToList();

            authorizationResults.Add(await authService.AuthorizeAsync(httpContext.User, Policies.MustBeAdmin));

            return authorizationResults.Any(r => r.Succeeded);
        }

        private static void ValidateNotNull<T>(T? value)
        {
            ArgumentNullException.ThrowIfNull(value);
        }
    }
}
