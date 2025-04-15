namespace TodoListApp.WebApp.Authorization.Constants;

public static class Policies
{
    public const string MustBeAdmin = nameof(MustBeAdmin);

    public const string MustBeOwnerOfTodoList = nameof(MustBeOwnerOfTodoList);

    public const string MustBeOwnerOfTodoTask = nameof(MustBeOwnerOfTodoTask);

    public const string MustBeOwnerOfTodoTaskComment = nameof(MustBeOwnerOfTodoTaskComment);

    public const string MustBeEditorOfTodoList = nameof(MustBeEditorOfTodoList);

    public const string MustBeEditorOfTodoTask = nameof(MustBeEditorOfTodoTask);

    public const string MustBeEditorOfTodoTaskComment = nameof(MustBeEditorOfTodoTaskComment);
}
