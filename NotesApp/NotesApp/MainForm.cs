using System;
using System.Windows.Forms;

namespace NotesApp
{
    public partial class MainForm : Form
    {
        private NoteManager noteManager;
        private Note currentNote;

        public MainForm()
        {
            InitializeComponent();
            noteManager = new NoteManager();
            UpdateList();
        }

        private void UpdateList()
        {
            listNotes.DataSource = null;
            listNotes.DataSource = noteManager.Notes;
        }

        private void listNotes_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentNote = listNotes.SelectedItem as Note;
            if (currentNote == null) return;

            textTitle.Text = currentNote.Title;
            textContent.Text = currentNote.Content;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            textTitle.Clear();
            textContent.Clear();
            currentNote = null;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textTitle.Text))
            {
                MessageBox.Show("Введіть назву замітки");
                return;
            }

            if (currentNote == null)
            {
                currentNote = new Note
                {
                    Title = textTitle.Text,
                    Content = textContent.Text,
                    CreatedDate = DateTime.Now
                };
                noteManager.Notes.Add(currentNote);
            }
            else
            {
                currentNote.Content = textContent.Text;
            }

            noteManager.SaveNote(currentNote);
            UpdateList();
            MessageBox.Show("Замітка збережена");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentNote == null) return;

            if (MessageBox.Show("Видалити замітку??", "Підтвердження",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                noteManager.DeleteNote(currentNote);
                textTitle.Clear();
                textContent.Clear();
                UpdateList();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            listNotes.DataSource = noteManager.Search(txtSearch.Text);
        }
    }
}
