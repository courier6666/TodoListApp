using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TodoListApp.DatabaseAccess;
using TodoListApp.DatabaseAccess.Entities;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.MappingExtensions;
using TodoListApp.WebApi.Services.Models;
using TodoListApp.WebApi.Services.Models.Enums;

namespace TodoListApp.WebApi.Services;
public class TodoTaskTagDatabaseService : ITodoTaskTagDatabaseService
{
    private readonly TodoListDbContext dbContext;

    public TodoTaskTagDatabaseService(TodoListDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        this.dbContext = dbContext;
    }

    public void Add(TodoTaskTag entity)
    {
        var newEntity = entity.MapToTodoTaskTag();
        _ = this.dbContext.Add(newEntity);
    }

    public async Task AddAsync(TodoTaskTag entity, CancellationToken? token = null)
    {
        var newEntity = entity.MapToTodoTaskTag();
        _ = await this.dbContext.AddAsync(newEntity, token ?? CancellationToken.None);
    }

    public async Task<ModifyTodoTaskTagsResult> AddExistingTagToTodoTaskAsync(long todoTaskTagId, long todoTaskId, CancellationToken? token = null)
    {
        var foundTodoTask = await this.dbContext.TodoTasks.
            Include(t => t.Tags).
            FirstOrDefaultAsync(t => t.Id == todoTaskId, token ?? CancellationToken.None);

        if (foundTodoTask == null)
        {
            return ModifyTodoTaskTagsResult.TaskNotFound;
        }

        var foundTag = await this.dbContext.TodoTaskTags.FindAsync(todoTaskTagId, token ?? CancellationToken.None);

        if (foundTag == null)
        {
            return ModifyTodoTaskTagsResult.TagNotFound;
        }

        foundTodoTask.Tags.Add(foundTag);
        return ModifyTodoTaskTagsResult.Success;
    }

    public async Task<ModifyTodoTaskTagsResult> AddNewTagToTodoTaskAsync(TodoTaskTag todoTaskTag, long todoTaskId, CancellationToken? token = null)
    {
        ArgumentNullException.ThrowIfNull(todoTaskTag);

        var foundTodoTask = await this.dbContext.TodoTasks.
            Include(t => t.Tags).
            FirstOrDefaultAsync(t => t.Id == todoTaskId, token ?? CancellationToken.None);

        if (foundTodoTask == null)
        {
            return ModifyTodoTaskTagsResult.TaskNotFound;
        }

        var foundTagByName = await this.dbContext.TodoTaskTags.FirstOrDefaultAsync(t => t.TagName == todoTaskTag.TagName, token ?? CancellationToken.None);

        if (foundTagByName != null)
        {
            foundTodoTask.Tags.Add(foundTagByName);
            return ModifyTodoTaskTagsResult.Success;
        }

        foundTodoTask.Tags.Add(new TodoTaskTagEntity()
        {
            TagName = todoTaskTag.TagName,
        });

        return ModifyTodoTaskTagsResult.Success;
    }

    public bool DeleteById(long id)
    {
        var foundTaskTag = this.dbContext.TodoTaskTags.Find(id);

        if (foundTaskTag != null)
        {
            _ = this.dbContext.TodoTaskTags.Remove(foundTaskTag);
            return true;
        }

        return false;
    }

    public async Task<IEnumerable<TodoTaskTag>> GetAllAsync(CancellationToken? token = null)
    {
        return await this.dbContext.TodoTaskTags.
            AsNoTracking().
            Select(t => t.MapToTodoTaskTag()).
            ToListAsync(token ?? CancellationToken.None);
    }

    public async Task<IEnumerable<TodoTaskTag>?> GetAssignedTagsForTaskAsync(long taskId, CancellationToken? token = null)
    {
        var foundTask = await this.dbContext.TodoTasks.
            Include(t => t.Tags).
            FirstOrDefaultAsync(t => t.Id == taskId, token ?? CancellationToken.None);

        if (foundTask == null)
        {
            return null;
        }

        var tags = foundTask.Tags.Select(t => new TodoTaskTag()
        {
            Id = t.Id,
            TagName = t.TagName,
        }).ToList();

        return tags;
    }

    public async Task<PagingInfo<TodoTaskTag>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = null)
    {
        if (page <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
        }

        if (pageLength <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
        }

        var query = this.dbContext.TodoTaskTags.AsNoTracking();
        var totalCount = await query.CountAsync(token ?? CancellationToken.None);
        var pagedItems = await query.Skip((page - 1) * pageLength)
            .Take(pageLength).Select(t => t.MapToTodoTaskTag())
            .ToListAsync(token ?? CancellationToken.None);

        return new PagingInfo<TodoTaskTag>(pagedItems, totalCount, page, pageLength);
    }

    public async Task<TodoTaskTag?> GetByIdAsync(long id, CancellationToken? token = null)
    {
        return (await this.dbContext.TodoTaskTags.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, token ?? CancellationToken.None))?.MapToTodoTaskTag();
    }

    public async Task<TodoTaskTag?> GetByTagNameAsync(string tagName, CancellationToken? token = null)
    {
        return (await this.dbContext.TodoTaskTags.
            AsNoTracking().
            FirstOrDefaultAsync(t => t.TagName == tagName, token ?? CancellationToken.None))?.
            MapToTodoTaskTag();
    }

    public async Task<IEnumerable<TodoTaskTag>?> GetUnassignedTagsForTaskAsync(long taskId, CancellationToken? token = null)
    {
        var foundTask = await this.dbContext.TodoTasks.
            AsNoTracking().
            FirstOrDefaultAsync(t => t.Id == taskId, token ?? CancellationToken.None);

        if (foundTask == null)
        {
            return null;
        }

        var foundUnassignedTags = await this.dbContext.TodoTaskTags
            .Where(t => !t.Tasks.Any(task => task.Id == taskId)).Select(t => new TodoTaskTag()
            {
                Id = t.Id,
                TagName = t.TagName,
            }).ToListAsync(token ?? CancellationToken.None);

        return foundUnassignedTags;
    }

    public async Task<ModifyTodoTaskTagsResult> RemoveTagFromTodoTaskAsync(long todoTaskTagId, long todoTaskId, CancellationToken? token = null)
    {
        var foundTodoTask = await this.dbContext.TodoTasks.
            Include(t => t.Tags).
            FirstOrDefaultAsync(t => t.Id == todoTaskId, token ?? CancellationToken.None);

        if (foundTodoTask == null)
        {
            return ModifyTodoTaskTagsResult.TaskNotFound;
        }

        var foundTag = await this.dbContext.TodoTaskTags.FindAsync(todoTaskTagId, token ?? CancellationToken.None);

        if (foundTag == null)
        {
            return ModifyTodoTaskTagsResult.TagNotFound;
        }

        if (!foundTodoTask.Tags.Any(t => t.Id == todoTaskTagId))
        {
            return ModifyTodoTaskTagsResult.ExistingTagInTaskNotFound;
        }

        _ = foundTodoTask.Tags.Remove(foundTag);
        return ModifyTodoTaskTagsResult.Success;
    }

    public void Save()
    {
        _ = this.dbContext.SaveChanges();
    }

    public async Task SaveAsync(CancellationToken? token = null)
    {
        _ = await this.dbContext.SaveChangesAsync(token ?? CancellationToken.None);
    }

    public bool Update(TodoTaskTag entity)
    {
        var foundTaskTag = this.dbContext.TodoTaskTags.Find(entity.Id);

        if (foundTaskTag == null)
        {
            return false;
        }

        foundTaskTag.TagName = entity.TagName;
        return true;
    }
}
