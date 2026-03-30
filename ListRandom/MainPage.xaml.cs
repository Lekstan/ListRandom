using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ListRandom;

public partial class MainPage : ContentPage
{
    Dictionary<string, List<string>> data = new();
    string path = Path.Combine(FileSystem.AppDataDirectory, "data.txt");

    public MainPage()
    {
        InitializeComponent();
        Load();
        Refresh();
    }

    void Refresh()
    {
        ClassPicker.ItemsSource = null;
        ClassPicker.ItemsSource = data.Keys.ToList();
    }

    void Save()
    {
        using (StreamWriter w = new StreamWriter(path))
        {
            foreach (var c in data)
            {
                w.WriteLine("[" + c.Key + "]");

                foreach (var s in c.Value)
                    w.WriteLine(s);

                w.WriteLine();
            }
        }
    }

    void Load()
    {
        data.Clear();

        if (!File.Exists(path)) return;

        string cls = null;

        foreach (var line in File.ReadAllLines(path))
        {
            if (line.StartsWith("[") && line.EndsWith("]"))
            {
                cls = line.Trim('[', ']');
                data[cls] = new List<string>();
            }
            else if (!string.IsNullOrWhiteSpace(line) && cls != null)
            {
                data[cls].Add(line);
            }
        }
    }

    void AddStudent(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ClassEntry.Text) || string.IsNullOrWhiteSpace(StudentEntry.Text))
            return;

        if (!data.ContainsKey(ClassEntry.Text))
            data[ClassEntry.Text] = new List<string>();

        data[ClassEntry.Text].Add(StudentEntry.Text);

        Save();
        Refresh();

        StudentEntry.Text = "";
    }

    void ChangeClass(object sender, EventArgs e)
    {
        if (ClassPicker.SelectedItem == null) return;

        string cls = ClassPicker.SelectedItem.ToString();
        List.ItemsSource = data[cls];
    }

    void RemoveStudent(object sender, EventArgs e)
    {
        if (ClassPicker.SelectedItem == null || List.SelectedItem == null) return;

        string cls = ClassPicker.SelectedItem.ToString();
        string student = List.SelectedItem.ToString();

        data[cls].Remove(student);

        List.ItemsSource = null;
        List.ItemsSource = data[cls];

        Save();
    }

    void Draw(object sender, EventArgs e)
    {
        if (ClassPicker.SelectedItem == null) return;

        string cls = ClassPicker.SelectedItem.ToString();

        if (!data.ContainsKey(cls) || data[cls].Count == 0)
        {
            Result.Text = "Brak uczniów";
            return;
        }

        Random r = new Random();
        Result.Text = data[cls][r.Next(data[cls].Count)];
    }
}