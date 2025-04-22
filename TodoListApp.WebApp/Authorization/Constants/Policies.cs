namespace TodoListApp.WebApp.Authorization.Constants;

/// <summary>
/// Defines the names of authorization policies used in the application.
/// </summary>
public static class Policies
{
    /// <summary>
    /// Policy that requires the user to be an administrator.
    /// </summary>
    public const string MustBeAdmin = nameof(MustBeAdmin);

    /// <summary>
    /// Policy that requires the user to be the owner of the to-do list.
    /// </summary>
    public const string MustBeOwnerOfTodoList = nameof(MustBeOwnerOfTodoList);

    /// <summary>
    /// Policy that requires the user to be the owner of the to-do task.
    /// </summary>
    public const string MustBeOwnerOfTodoTask = nameof(MustBeOwnerOfTodoTask);

    /// <summary>
    /// Policy that requires the user to be the owner of the to-do task comment.
    /// </summary>
    public const string MustBeOwnerOfTodoTaskComment = nameof(MustBeOwnerOfTodoTaskComment);

    /// <summary>
    /// Policy that requires the user to be an editor of the to-do list.
    /// </summary>
    public const string MustBeEditorOfTodoList = nameof(MustBeEditorOfTodoList);

    /// <summary>
    /// Policy that requires the user to be an editor of the to-do task.
    /// </summary>
    public const string MustBeEditorOfTodoTask = nameof(MustBeEditorOfTodoTask);

    /// <summary>
    /// Policy that requires the user to be an editor of the to-do task comment.
    /// </summary>
    public const string MustBeEditorOfTodoTaskComment = nameof(MustBeEditorOfTodoTaskComment);
}
