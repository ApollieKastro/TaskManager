using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using TaskManeger.Models;

namespace TaskManeger.Services;

public interface IDataService
{
    List<TaskItem> Load();
    void Save(List<TaskItem> tasks);
}

public class JsonDataService : IDataService
{
    private readonly string _filePath;

    public JsonDataService()
    {
        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TaskManager"
        );
        Directory.CreateDirectory(appDataPath);
        _filePath = Path.Combine(appDataPath, "tasks.json");
    }

    public List<TaskItem> Load()
    {
        try
        {
            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                return JsonConvert.DeserializeObject<List<TaskItem>>(json) ?? new List<TaskItem>();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading data: {ex.Message}");
        }
        return new List<TaskItem>();
    }

    public void Save(List<TaskItem> tasks)
    {
        try
        {
            var json = JsonConvert.SerializeObject(tasks, Formatting.Indented);
            File.WriteAllText(_filePath, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error saving data: {ex.Message}");
        }
    }
}
