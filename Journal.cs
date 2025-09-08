using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class Journal
{
    private List<Entry> _entries = new List<Entry>();

    public void Add(Entry entry)
    {
        _entries.Add(entry);
    }

    public void Display()
    {
        if (_entries.Count == 0)
        {
            Console.WriteLine("No entries yet.");
            return;
        }
        foreach (var entry in _entries)
        {
            Console.WriteLine(entry);
        }
    }

    public void Save(string filename)
    {
        using (StreamWriter writer = new StreamWriter(filename))
        {
            foreach (var entry in _entries)
            {
                writer.WriteLine($"{entry.Date}|{entry.Mood}|{entry.Prompt}|{entry.Response}");
            }
        }
        Console.WriteLine($"Journal saved to {filename}");
    }

    public void Load(string filename)
    {
        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }
        _entries.Clear();
        foreach (var line in File.ReadAllLines(filename))
        {
            var parts = line.Split('|');
            if (parts.Length == 4)
            {
                var entry = new Entry(parts[2], parts[3], parts[1]);
                entry.Date = DateTime.Parse(parts[0]);
                _entries.Add(entry);
            }
        }
        Console.WriteLine($"Journal loaded from {filename}");
    }

    public void Search(string keyword)
    {
        var results = _entries.Where(e => e.Response.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        foreach (var entry in results)
        {
            Console.WriteLine(entry);
        }
    }

    public void DeleteLast()
    {
        if (_entries.Count > 0)
        {
            _entries.RemoveAt(_entries.Count - 1);
            Console.WriteLine("Last entry deleted.");
        }
        else
        {
            Console.WriteLine("No entries to delete.");
        }
    }
}
