using TodoListApp.DatabaseAccess;
using TodoListApp.DatabaseAccess.Entities;

namespace TodoListApp.WebApi.Data;

public static class SeedData
{
    public static void EnsureDbPopulated(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        using var context = scope.ServiceProvider.GetRequiredService<TodoListDbContext>();

        if (context.TodoLists.Any())
        {
            return;
        }

        context.TodoLists.AddRange(
                new TodoListEntity { Title = "Task1", Description = "Create new database context" },
                new TodoListEntity { Title = "Task2", Description = "Implement the repository pattern" },
                new TodoListEntity { Title = "Task3", Description = "Set up dependency injection" },
                new TodoListEntity { Title = "Task4", Description = "Configure logging" },
                new TodoListEntity { Title = "Task5", Description = "Implement unit tests" },
                new TodoListEntity { Title = "Task6", Description = "Create API controllers" },
                new TodoListEntity { Title = "Task7", Description = "Configure authentication and authorization" },
                new TodoListEntity { Title = "Task8", Description = "Set up CI/CD pipeline" },
                new TodoListEntity { Title = "Task9", Description = "Deploy to production environment" },
                new TodoListEntity { Title = "Task10", Description = "Monitor and optimize performance" },
                new TodoListEntity { Title = "Task11", Description = "Optimize database queries" },
                new TodoListEntity { Title = "Task12", Description = "Implement caching mechanisms" },
                new TodoListEntity { Title = "Task13", Description = "Enhance UI/UX design" },
                new TodoListEntity { Title = "Task14", Description = "Develop mobile-friendly interface" },
                new TodoListEntity { Title = "Task15", Description = "Improve error handling" },
                new TodoListEntity { Title = "Task16", Description = "Add localization support" },
                new TodoListEntity { Title = "Task17", Description = "Integrate third-party APIs" },
                new TodoListEntity { Title = "Task18", Description = "Implement role-based access control" },
                new TodoListEntity { Title = "Task19", Description = "Automate backup and recovery" },
                new TodoListEntity { Title = "Task20", Description = "Conduct security audits" },
                new TodoListEntity { Title = "Task21", Description = "Refactor legacy code" },
                new TodoListEntity { Title = "Task22", Description = "Create documentation" },
                new TodoListEntity { Title = "Task23", Description = "Conduct performance testing" },
                new TodoListEntity { Title = "Task24", Description = "Implement feature toggles" },
                new TodoListEntity { Title = "Task25", Description = "Configure CI/CD for staging" },
                new TodoListEntity { Title = "Task26", Description = "Integrate analytics tools" },
                new TodoListEntity { Title = "Task27", Description = "Set up cloud monitoring" },
                new TodoListEntity { Title = "Task28", Description = "Improve accessibility compliance" },
                new TodoListEntity { Title = "Task29", Description = "Enhance search functionality" },
                new TodoListEntity { Title = "Task30", Description = "Migrate to microservices architecture" },
                new TodoListEntity { Title = "Task31", Description = "Implement data encryption" },
                new TodoListEntity { Title = "Task32", Description = "Automate testing pipelines" },
                new TodoListEntity { Title = "Task33", Description = "Create RESTful API documentation" },
                new TodoListEntity { Title = "Task34", Description = "Implement continuous monitoring" },
                new TodoListEntity { Title = "Task35", Description = "Enhance logging capabilities" },
                new TodoListEntity { Title = "Task36", Description = "Improve data validation" },
                new TodoListEntity { Title = "Task37", Description = "Implement GDPR compliance" },
                new TodoListEntity { Title = "Task38", Description = "Develop customer feedback system" },
                new TodoListEntity { Title = "Task39", Description = "Integrate machine learning models" },
                new TodoListEntity { Title = "Task40", Description = "Automate infrastructure management" }
                );

        context.SaveChanges();
    }
}
