using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.ObjectModel;

namespace Notas.Models;

public class AllNotes
{
    public ObservableCollection<Note> Notes { get; set; } = new();

    public AllNotes()
    {
        LoadNotes();
    }

    public void LoadNotes()
    {
        Notes.Clear();
        string path = FileSystem.AppDataDirectory;

        var notes = Directory.EnumerateFiles(path, "*.notes.txt")
            .Select(file => new Note
            {
                Filename = file,
                Text = File.ReadAllText(file),
                Date = File.GetLastWriteTime(file)
            })
            .OrderByDescending(n => n.Date);

        foreach (var note in notes)
            Notes.Add(note);
    }
}
