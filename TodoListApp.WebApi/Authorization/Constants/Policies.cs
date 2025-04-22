namespace TodoListApp.WebApi.Authorization.Constants
{
    /// <summary>
    /// Contains the policy names used for authorization in the TodoListApp.
    /// </summary>
    public static class Policies
    {
        /// <summary>
        /// Policy requiring the user to be an admin.
        /// </summary>
        public const string MustBeAdmin = nameof(MustBeAdmin);

        /// <summary>
        /// Policy requiring the user to be the owner of a TodoList.
        /// </summary>
        public const string MustBeOwnerOfTodoList = nameof(MustBeOwnerOfTodoList);

        /// <summary>
        /// Policy requiring the user to be the owner of a TodoTask.
        /// </summary>
        public const string MustBeOwnerOfTodoTask = nameof(MustBeOwnerOfTodoTask);

        /// <summary>
        /// Policy requiring the user to be the owner of a TodoTaskComment.
        /// </summary>
        public const string MustBeOwnerOfTodoTaskComment = nameof(MustBeOwnerOfTodoTaskComment);

        /// <summary>
        /// Policy requiring the user to be an editor of a TodoList.
        /// </summary>
        public const string MustBeEditorOfTodoList = nameof(MustBeEditorOfTodoList);

        /// <summary>
        /// Policy requiring the user to be an editor of a TodoTask.
        /// </summary>
        public const string MustBeEditorOfTodoTask = nameof(MustBeEditorOfTodoTask);

        /// <summary>
        /// Policy requiring the user to be an editor of a TodoTaskComment.
        /// </summary>
        public const string MustBeEditorOfTodoTaskComment = nameof(MustBeEditorOfTodoTaskComment);
    }
}
