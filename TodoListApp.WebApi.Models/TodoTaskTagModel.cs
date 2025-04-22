using System.ComponentModel.DataAnnotations;
using TodoListApp.SharedFeatures.Validation.Attributes;

namespace TodoListApp.WebApi.Models
{
    /// <summary>
    /// Represents a tag that can be associated with one or more to-do tasks.
    /// </summary>
    public class TodoTaskTagModel
    {
        /// <summary>
        /// Gets or sets the unique identifier of the tag.
        /// </summary>
        public long? Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the tag.
        /// </summary>
        [Required]
        [MaxLength(100)]
        [TagName]
        public string TagName { get; set; } = default!;

        /// <summary>
        /// Gets or sets the collection of tasks associated with this tag.
        /// </summary>
        public ICollection<TodoTaskModel>? Tasks { get; set; } = default!;
    }
}
