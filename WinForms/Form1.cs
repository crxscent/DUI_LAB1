using System;
using System.IO;
using System.Windows.Forms;

namespace TextEditor
{
    public partial class Form1 : Form
    {
        private string? _currentFilePath;
        private bool _isModified;

        public Form1()
        {
            InitializeComponent();
            UpdateTitle();
            txtEditor.TextChanged += TxtEditor_TextChanged;
            this.FormClosing += Form1_FormClosing;
        }

        private void TxtEditor_TextChanged(object? sender, EventArgs e)
        {
            if (!_isModified)
            {
                _isModified = true;
                UpdateTitle();
            }
        }

        private void UpdateTitle()
        {
            string fileName = string.IsNullOrEmpty(_currentFilePath)
                ? "Untitled"
                : Path.GetFileName(_currentFilePath);
            string modified = _isModified ? " *" : "";
            this.Text = $"{fileName}{modified} - Text Editor";
        }

        private bool PromptSaveChanges()
        {
            if (!_isModified)
                return true;

            var result = MessageBox.Show(
                "The document has been modified. Do you want to save changes?",
                "Save Changes",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Warning);

            switch (result)
            {
                case DialogResult.Yes:
                    return SaveFile();
                case DialogResult.No:
                    return true;
                case DialogResult.Cancel:
                default:
                    return false;
            }
        }

        private void NewFile_Click(object? sender, EventArgs e)
        {
            if (!PromptSaveChanges())
                return;

            txtEditor.Clear();
            _currentFilePath = null;
            _isModified = false;
            UpdateTitle();
        }

        private void OpenFile_Click(object? sender, EventArgs e)
        {
            if (!PromptSaveChanges())
                return;

            using var openDialog = new OpenFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                Title = "Open File"
            };

            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using var reader = new StreamReader(openDialog.FileName);
                    txtEditor.Text = reader.ReadToEnd();
                    _currentFilePath = openDialog.FileName;
                    _isModified = false;
                    UpdateTitle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Error opening file: {ex.Message}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private bool SaveFile()
        {
            if (string.IsNullOrEmpty(_currentFilePath))
                return SaveFileAs();

            return WriteFile(_currentFilePath);
        }

        private bool SaveFileAs()
        {
            using var saveDialog = new SaveFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                Title = "Save File As"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                return WriteFile(saveDialog.FileName);
            }

            return false;
        }

        private bool WriteFile(string path)
        {
            try
            {
                using var writer = new StreamWriter(path);
                writer.Write(txtEditor.Text);
                _currentFilePath = path;
                _isModified = false;
                UpdateTitle();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error saving file: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        private void SaveFile_Click(object? sender, EventArgs e)
        {
            SaveFile();
        }

        private void SaveFileAs_Click(object? sender, EventArgs e)
        {
            SaveFileAs();
        }

        private void Exit_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!PromptSaveChanges())
            {
                e.Cancel = true;
            }
        }
    }
}
