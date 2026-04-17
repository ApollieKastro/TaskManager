using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskManeger.Models;
using TaskManeger.Services;
using TaskStatus = TaskManeger.Models.TaskStatus;
using Priority = TaskManeger.Models.Priority;

namespace TaskManeger.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IDataService _dataService;
    private List<TaskItem> _allTasks = new();

    [ObservableProperty]
    private ObservableCollection<TaskItem> _tasks = new();

    [ObservableProperty]
    private TaskItem? _selectedTask;

    [ObservableProperty]
    private TaskItem? _editingTask;

    [ObservableProperty]
    private bool _isEditing;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private TaskStatus? _filterStatus;

    [ObservableProperty]
    private Priority? _filterPriority;

    [ObservableProperty]
    private string _sortBy = "Date";

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public Array TaskStatuses => Enum.GetValues(typeof(TaskStatus));
    public Array Priorities => Enum.GetValues(typeof(Priority));

    public MainViewModel(IDataService dataService)
    {
        _dataService = dataService;
        LoadTasks();
    }

    private void LoadTasks()
    {
        _allTasks = _dataService.Load();
        ApplyFilters();
    }

    private void SaveTasks()
    {
        _dataService.Save(_allTasks);
    }

    partial void OnSearchTextChanged(string value) => ApplyFilters();
    partial void OnFilterStatusChanged(TaskStatus? value) => ApplyFilters();
    partial void OnFilterPriorityChanged(Priority? value) => ApplyFilters();
    partial void OnSortByChanged(string value) => ApplyFilters();

    private void ApplyFilters()
    {
        var filtered = _allTasks.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.ToLower();
            filtered = filtered.Where(t => 
                (t.Title ?? string.Empty).ToLower().Contains(search) ||
                (t.Description ?? string.Empty).ToLower().Contains(search));
        }

        if (FilterStatus.HasValue)
        {
            filtered = filtered.Where(t => t.Status == FilterStatus.Value);
        }

        if (FilterPriority.HasValue)
        {
            filtered = filtered.Where(t => t.Priority == FilterPriority.Value);
        }

        filtered = SortBy switch
        {
            "Title" => filtered.OrderBy(t => t.Title),
            "Date" => filtered.OrderByDescending(t => t.CreatedDate),
            _ => filtered
        };

        Tasks = new ObservableCollection<TaskItem>(filtered);
    }

    [RelayCommand]
    private void AddNew()
    {
        EditingTask = new TaskItem { CreatedDate = DateTime.Now };
        IsEditing = true;
        ErrorMessage = string.Empty;
    }

    [RelayCommand(CanExecute = nameof(CanEdit))]
    private void Edit()
    {
        if (SelectedTask == null) return;
        EditingTask = SelectedTask.Clone();
        IsEditing = true;
        ErrorMessage = string.Empty;
    }

    private bool CanEdit() => SelectedTask != null;

    [RelayCommand]
    private void Save()
    {
        if (EditingTask == null) return;

        if (EditingTask.Id == Guid.Empty)
        {
            EditingTask.Id = Guid.NewGuid();
        }

        if (string.IsNullOrWhiteSpace(EditingTask.Title))
        {
            ErrorMessage = "Название обязательно";
            return;
        }

        var existing = _allTasks.FirstOrDefault(t => t.Id == EditingTask.Id);
        if (existing != null)
        {
            var index = _allTasks.IndexOf(existing);
            _allTasks[index] = EditingTask;
        }
        else
        {
            _allTasks.Add(EditingTask);
        }

        SaveTasks();
        ApplyFilters();
        IsEditing = false;
        EditingTask = null;
        ErrorMessage = string.Empty;
    }

    [RelayCommand]
    private void Cancel()
    {
        IsEditing = false;
        EditingTask = null;
        ErrorMessage = string.Empty;
    }

    [RelayCommand]
    private void Delete()
    {
        if (SelectedTask == null) return;
        
        System.Diagnostics.Debug.WriteLine($"Deleting task: {SelectedTask.Title}");
        
        var taskToDelete = SelectedTask;
        _allTasks.Remove(taskToDelete);
        
        System.Diagnostics.Debug.WriteLine($"Tasks remaining: {_allTasks.Count}");
        
        SaveTasks();
        SelectedTask = null;
        ApplyFilters();
        
        NotifyCanExecuteChanged();
    }
    
    private void NotifyCanExecuteChanged()
    {
        DeleteCommand.NotifyCanExecuteChanged();
        EditCommand.NotifyCanExecuteChanged();
    }
    
    partial void OnSelectedTaskChanged(TaskItem? value)
    {
        NotifyCanExecuteChanged();
    }

    [RelayCommand]
    private void ClearFilters()
    {
        SearchText = string.Empty;
        FilterStatus = null;
        FilterPriority = null;
        SortBy = "Date";
    }
}
