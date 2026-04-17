using System;
using CommunityToolkit.Mvvm.ComponentModel;
using TaskStatus = TaskManeger.Models.TaskStatus;
using Priority = TaskManeger.Models.Priority;

namespace TaskManeger.Models;

public partial class TaskItem : ObservableObject
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _description = string.Empty;

    [ObservableProperty]
    private DateTime _createdDate = DateTime.Now;

    [ObservableProperty]
    private TaskStatus _status = TaskStatus.New;

    [ObservableProperty]
    private Priority _priority = Priority.Medium;

    public TaskItem Clone()
    {
        return new TaskItem
        {
            Id = this.Id,
            Title = this.Title,
            Description = this.Description,
            CreatedDate = this.CreatedDate,
            Status = this.Status,
            Priority = this.Priority
        };
    }
}
