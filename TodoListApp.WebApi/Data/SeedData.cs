using TodoListApp.DatabaseAccess;
using TodoListApp.DatabaseAccess.Entities;

namespace TodoListApp.WebApi.Data
{
    /// <summary>
    /// A static class to populate the database with initial data.
    /// </summary>
    internal static class SeedData
    {
        /// <summary>
        /// Ensures that the database is populated with seed data if it is empty.
        /// This method is typically called during the application startup to ensure that
        /// required initial data (like to-do lists and tasks) is present in the database.
        /// </summary>
        /// <param name="app">The IApplicationBuilder instance used to configure the application's request pipeline.</param>
        public static void EnsureDbPopulated(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            using var context = scope.ServiceProvider.GetRequiredService<TodoListDbContext>();

            context.TodoLists.AddRange(
                new TodoListEntity
                {
                    Title = "Development Tasks",
                    Description = "Tasks related to application development",
                    Tasks = new List<TodoTaskEntity>
                    {
                        new TodoTaskEntity { Title = "Set up database", Description = "Initialize the database schema", TaskDueDate = DateTime.Now.AddDays(5), StatusId = 1 },
                        new TodoTaskEntity { Title = "Implement authentication", Description = "Secure the application with login functionality", TaskDueDate = DateTime.Now.AddDays(10), StatusId = 1 },
                        new TodoTaskEntity { Title = "Integrate CI/CD pipeline", Description = "Automate deployment process", TaskDueDate = DateTime.Now.AddDays(12), StatusId = 1 },
                    },
                },
                new TodoListEntity
                {
                    Title = "Testing and QA",
                    Description = "Tasks related to software testing",
                    Tasks = new List<TodoTaskEntity>
                    {
                        new TodoTaskEntity { Title = "Write unit tests", Description = "Ensure code quality with unit tests", TaskDueDate = DateTime.Now.AddDays(7), StatusId = 1 },
                        new TodoTaskEntity { Title = "Perform security audit", Description = "Check for security vulnerabilities", TaskDueDate = DateTime.Now.AddDays(15), StatusId = 1 },
                        new TodoTaskEntity { Title = "Conduct load testing", Description = "Test system performance under high traffic", TaskDueDate = DateTime.Now.AddDays(20), StatusId = 1 },
                    },
                },
                new TodoListEntity
                {
                    Title = "UI/UX Enhancements",
                    Description = "Tasks related to improving user experience",
                    Tasks = new List<TodoTaskEntity>
                    {
                        new TodoTaskEntity { Title = "Revamp dashboard UI", Description = "Improve design and layout of the dashboard", TaskDueDate = DateTime.Now.AddDays(14), StatusId = 1 },
                        new TodoTaskEntity { Title = "Add dark mode", Description = "Implement dark mode theme for better UX", TaskDueDate = DateTime.Now.AddDays(18), StatusId = 1 },
                        new TodoTaskEntity { Title = "Optimize mobile responsiveness", Description = "Ensure UI works well on all screen sizes", TaskDueDate = DateTime.Now.AddDays(21), StatusId = 1 },
                    },
                },
                new TodoListEntity
                {
                    Title = "Security Improvements",
                    Description = "Enhancing security measures",
                    Tasks = new List<TodoTaskEntity>
                    {
                        new TodoTaskEntity { Title = "Implement OAuth 2.0", Description = "Enhance authentication with OAuth 2.0", TaskDueDate = DateTime.Now.AddDays(8), StatusId = 1 },
                        new TodoTaskEntity { Title = "Enable two-factor authentication", Description = "Increase account security with 2FA", TaskDueDate = DateTime.Now.AddDays(12), StatusId = 1 },
                        new TodoTaskEntity { Title = "Encrypt sensitive data", Description = "Use AES encryption for storing critical data", TaskDueDate = DateTime.Now.AddDays(16), StatusId = 1 },
                    },
                },
                new TodoListEntity
                {
                    Title = "Performance Optimization",
                    Description = "Tasks to improve application speed and efficiency",
                    Tasks = new List<TodoTaskEntity>
                    {
                        new TodoTaskEntity { Title = "Optimize database queries", Description = "Refactor queries for better performance", TaskDueDate = DateTime.Now.AddDays(10), StatusId = 1 },
                        new TodoTaskEntity { Title = "Implement caching", Description = "Reduce load time using caching techniques", TaskDueDate = DateTime.Now.AddDays(14), StatusId = 1 },
                        new TodoTaskEntity { Title = "Use lazy loading", Description = "Optimize data loading strategy", TaskDueDate = DateTime.Now.AddDays(18), StatusId = 1 },
                    },
                },
                new TodoListEntity
                {
                    Title = "Marketing and Outreach",
                    Description = "Tasks related to product marketing",
                    Tasks = new List<TodoTaskEntity>
                    {
                        new TodoTaskEntity { Title = "Create landing page", Description = "Design and develop a marketing landing page", TaskDueDate = DateTime.Now.AddDays(20), StatusId = 1 },
                        new TodoTaskEntity { Title = "Set up social media ads", Description = "Launch paid campaigns on social platforms", TaskDueDate = DateTime.Now.AddDays(25), StatusId = 1 },
                        new TodoTaskEntity { Title = "Optimize SEO strategy", Description = "Improve website ranking on search engines", TaskDueDate = DateTime.Now.AddDays(30), StatusId = 1 },
                    },
                });

            _ = context.SaveChanges();
        }
    }
}
