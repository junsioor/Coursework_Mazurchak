namespace NotesApp
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listNotes = new ListBox();
            txtSearch = new TextBox();
            textTitle = new TextBox();
            textContent = new TextBox();
            buttonNew = new Button();
            buttonSave = new Button();
            buttonDell = new Button();
            SuspendLayout();
            // 
            // listNotes
            // 
            listNotes.FormattingEnabled = true;
            listNotes.Location = new Point(10, 50);
            listNotes.Name = "listNotes";
            listNotes.Size = new Size(250, 444);
            listNotes.TabIndex = 0;
            listNotes.SelectedIndexChanged += listNotes_SelectedIndexChanged;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(10, 15);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Пошук...";
            txtSearch.Size = new Size(250, 27);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // textTitle
            // 
            textTitle.Location = new Point(270, 15);
            textTitle.Name = "textTitle";
            textTitle.PlaceholderText = "Введіть назву замітки... ";
            textTitle.Size = new Size(580, 27);
            textTitle.TabIndex = 2;
            // 
            // textContent
            // 
            textContent.Location = new Point(270, 50);
            textContent.Multiline = true;
            textContent.Name = "textContent";
            textContent.ScrollBars = ScrollBars.Vertical;
            textContent.Size = new Size(580, 420);
            textContent.TabIndex = 3;
            // 
            // buttonNew
            // 
            buttonNew.BackColor = SystemColors.GradientActiveCaption;
            buttonNew.Location = new Point(270, 490);
            buttonNew.Name = "buttonNew";
            buttonNew.Size = new Size(100, 30);
            buttonNew.TabIndex = 4;
            buttonNew.Text = "Нова замітка";
            buttonNew.UseVisualStyleBackColor = false;
            buttonNew.Click += btnNew_Click;
            // 
            // buttonSave
            // 
            buttonSave.BackColor = SystemColors.GradientActiveCaption;
            buttonSave.Location = new Point(380, 490);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(120, 30);
            buttonSave.TabIndex = 5;
            buttonSave.Text = "Зберегти";
            buttonSave.UseVisualStyleBackColor = false;
            buttonSave.Click += btnSave_Click;
            // 
            // buttonDell
            // 
            buttonDell.BackColor = Color.LightCoral;
            buttonDell.Location = new Point(510, 490);
            buttonDell.Name = "buttonDell";
            buttonDell.Size = new Size(120, 30);
            buttonDell.TabIndex = 6;
            buttonDell.Text = "Видалити";
            buttonDell.UseVisualStyleBackColor = false;
            buttonDell.Click += btnDelete_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SkyBlue;
            ClientSize = new Size(882, 553);
            Controls.Add(buttonDell);
            Controls.Add(buttonSave);
            Controls.Add(buttonNew);
            Controls.Add(textContent);
            Controls.Add(textTitle);
            Controls.Add(txtSearch);
            Controls.Add(listNotes);
            ForeColor = SystemColors.Desktop;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Замітки ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listNotes;
        private TextBox txtSearch;
        private TextBox textTitle;
        private TextBox textContent;
        private Button buttonNew;
        private Button buttonSave;
        private Button buttonDell;
    }
}