using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NotesApp
{
    public class NoteManager
    {
        public List<Note> Notes { get; private set; }
        private readonly string notesPath;

        public NoteManager()
        {
            notesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Notes");
            if (!Directory.Exists(notesPath))
                Directory.CreateDirectory(notesPath);

            Notes = new List<Note>();
            LoadNotes();
        }

        public void LoadNotes()
        {
            Notes.Clear();
            foreach (var file in Directory.GetFiles(notesPath, "*.txt"))
            {
                var lines = File.ReadAllLines(file);
                if (lines.Length < 3) continue;

                Notes.Add(new Note
                {
                    Title = Path.GetFileNameWithoutExtension(file),
                    CreatedDate = DateTime.Parse(lines[0]),
                    ModifiedDate = DateTime.Parse(lines[1]),
                    Content = string.Join(Environment.NewLine, lines.Skip(2))
                });
            }
        }

        public void SaveNote(Note note)
        {
            string filePath = Path.Combine(notesPath, note.Title + ".txt");

            File.WriteAllLines(filePath, new[]
            {
                note.CreatedDate.ToString(),
                DateTime.Now.ToString(),
                note.Content
            });
        }

        public void DeleteNote(Note note)
        {
            string filePath = Path.Combine(notesPath, note.Title + ".txt");
            if (File.Exists(filePath))
                File.Delete(filePath);

            Notes.Remove(note);
        }

        public List<Note> Search(string text)
        {
            return Notes
                .Where(n => n.Title.Contains(text, StringComparison.OrdinalIgnoreCase)
                         || n.Content.Contains(text, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
