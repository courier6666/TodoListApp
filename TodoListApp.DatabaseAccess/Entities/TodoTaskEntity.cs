namespace TodoListApp.DatabaseAccess.Entities
{
    public class TodoTaskEntity : Entity
    {
        public TodoTaskEntity()
        {
        }

        public TodoTaskEntity(long id)
            : base(id)
        {
        }

        public string Title { get; set; } = default!;

        public string Description { get; set; } = default!;

        public DateTime CreatedDate { get; set; } = default!;

        public DateTime TaskDueDate { get; set; } = default!;

        public long StatusId { get; set; }

        public TodoTaskStatusEntity Status { get; set; } = default!;

        public long? AssigneeId { get; set; }

        public long TodoListId { get; set; }

        public TodoListEntity TodoList { get; set; } = default!;

        public virtual ICollection<TodoTaskTagEntity> Tags { get; set; } = default!;

        public virtual ICollection<TodoTaskCommentEntity> Comments { get; set; } = default!;
    }
}
