using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;

namespace TextEditorWPF
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private string? _currentFilePath;
        private bool _isModified;
        private string _documentText = string.Empty;
        private string _statusText = "Ready";
        private string _characterCount = "Characters: 0";
        private bool _suppressModifiedFlag;

        public event PropertyChangedEventHandler? PropertyChanged;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            NewCommand = new RelayCommand(_ => NewFile());
            OpenCommand = new RelayCommand(_ => OpenFile());
            SaveCommand = new RelayCommand(_ => SaveFile());
            SaveAsCommand = new RelayCommand(_ => SaveFileAs());
        }

        #region Properties

        public string DocumentText
        {
            get => _documentText;
            set
            {
                if (_documentText != value)
                {
                    _documentText = value;
                    OnPropertyChanged();
                }
            }
        }

        public string WindowTitle
        {
            get
            {
                string fileName = string.IsNullOrEmpty(_currentFilePath)
                    ? "Untitled"
                    : Path.GetFileName(_currentFilePath);
                string modified = _isModified ? " *" : "";
                return $"{fileName}{modified} - Text Editor (WPF)";
            }
        }

        public string StatusText
        {
            get => _statusText;
            set { _statusText = value; OnPropertyChanged(); }
        }

        public string CharacterCount
        {
            get => _characterCount;
            set { _characterCount = value; OnPropertyChanged(); }
        }

        public ICommand NewCommand { get; }
        public ICommand OpenCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand SaveAsCommand { get; }

        #endregion

        #region File Operations

        private void NewFile()
        {
            if (!PromptSaveChanges())
                return;

            _suppressModifiedFlag = true;
            DocumentText = string.Empty;
            _suppressModifiedFlag = false;

            _currentFilePath = null;
            _isModified = false;
            OnPropertyChanged(nameof(WindowTitle));
            StatusText = "New file created";
            UpdateCharacterCount();
        }

        private void OpenFile()
        {
            if (!PromptSaveChanges())
                return;

            var openDialog = new OpenFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                Title = "Open File"
            };

            if (openDialog.ShowDialog() == true)
            {
                try
                {
                    using var reader = new StreamReader(openDialog.FileName);
                    _suppressModifiedFlag = true;
                    DocumentText = reader.ReadToEnd();
                    _suppressModifiedFlag = false;

                    _currentFilePath = openDialog.FileName;
                    _isModified = false;
                    OnPropertyChanged(nameof(WindowTitle));
                    StatusText = $"Opened: {_currentFilePath}";
                    UpdateCharacterCount();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Error opening file: {ex.Message}",
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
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
            var saveDialog = new SaveFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                Title = "Save File As"
            };

            if (saveDialog.ShowDialog() == true)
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
                writer.Write(DocumentText);

                _currentFilePath = path;
                _isModified = false;
                OnPropertyChanged(nameof(WindowTitle));
                StatusText = $"Saved: {_currentFilePath}";
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error saving file: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return false;
            }
        }

        private bool PromptSaveChanges()
        {
            if (!_isModified)
                return true;

            var result = MessageBox.Show(
                "The document has been modified. Do you want to save changes?",
                "Save Changes",
                MessageBoxButton.YesNoCancel,
                MessageBoxImage.Warning);

            switch (result)
            {
                case MessageBoxResult.Yes:
                    return SaveFile();
                case MessageBoxResult.No:
                    return true;
                case MessageBoxResult.Cancel:
                default:
                    return false;
            }
        }

        private void UpdateCharacterCount()
        {
            CharacterCount = $"Characters: {DocumentText.Length}";
        }

        #endregion

        #region Event Handlers

        private void TxtEditor_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (!_suppressModifiedFlag && !_isModified)
            {
                _isModified = true;
                OnPropertyChanged(nameof(WindowTitle));
            }
            UpdateCharacterCount();
        }

        private void NewFile_Click(object sender, RoutedEventArgs e) => NewFile();
        private void OpenFile_Click(object sender, RoutedEventArgs e) => OpenFile();
        private void SaveFile_Click(object sender, RoutedEventArgs e) => SaveFile();
        private void SaveFileAs_Click(object sender, RoutedEventArgs e) => SaveFileAs();
        private void Exit_Click(object sender, RoutedEventArgs e) => Close();

        private void Window_Closing(object? sender, CancelEventArgs e)
        {
            if (!PromptSaveChanges())
            {
                e.Cancel = true;
            }
        }

        #endregion

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    /// <summary>
    /// Simple ICommand implementation for MVVM-style command binding.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
        public void Execute(object? parameter) => _execute(parameter);
    }
}
