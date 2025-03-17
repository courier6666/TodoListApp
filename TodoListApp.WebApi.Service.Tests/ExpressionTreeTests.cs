using System.Linq.Expressions;
using System.Reflection;
using TodoListApp.DatabaseAccess.Entities;
using TodoListApp.SharedFeatures.QueryFilters;
using TodoListApp.WebApi.Services;

namespace TodoListApp.WebApi.Service.Tests;

public class TestsExpressionTrees
{
    [Test]
    public void Test1()
    {
        Type type = typeof(TodoTaskDatabaseService);
        MethodInfo? method = type.GetMethod("BuildTodoTaskFilterExpression", BindingFlags.Static | BindingFlags.NonPublic);

        var filter = new TodoTaskFilter()
        {
            MinCreateDate = DateTime.Now,
            MaxCreateDate = DateTime.Now,
            Status = "Not Created",
        };

        var result = (Expression<Func<TodoTaskEntity, bool>>)method.Invoke(null, new[] { filter });

        string s = result.ToString();

        Assert.IsNotNull(result);
    }
}
