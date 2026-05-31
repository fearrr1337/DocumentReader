using CommunityToolkit.Mvvm.Input;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;

namespace DocumentReader.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private readonly IFileDialogService _fileDialogService;
        private string? _selectedFilePath;
        private object? _currentContent;

        public string? SelectedFilePath
        {
            get => _selectedFilePath;
            set
            {
                _selectedFilePath = value;
                OnPropertyChanged(nameof(SelectedFilePath));
            }
        }

        public object? CurrentContent
        {
            get => _currentContent;
            set
            {
                _currentContent = value;
                OnPropertyChanged(nameof(CurrentContent));
            }
        }

        public ICommand OpenFileCommand { get; }

        public MainWindowViewModel()
        {
            _fileDialogService = new FileDialogService();
            OpenFileCommand = new RelayCommand(async () => await SelectFileAsync());
        }

        public MainWindowViewModel(IFileDialogService fileDialogService)
        {
            _fileDialogService = fileDialogService;
            OpenFileCommand = new RelayCommand(async () => await SelectFileAsync());
        }


        private async Task SelectFileAsync()
        {
            var result = await _fileDialogService.OpenFileDialogAsync("Выберите документ");

            if (result != null)
            {
                SelectedFilePath = result;
            }

            try
            {
                string extension = Path.GetExtension(result).ToLower();

                if (extension == ".txt" || extension == ".log" || extension == ".json")
                {
                    CurrentContent = await File.ReadAllTextAsync(result);
                }
                else if (extension == ".pdf")
                {
                    CurrentContent = "Здесь будет отображаться PDF-документ";
                }
                else
                {
                    CurrentContent = "Неподдерживаемый формат файла.";
                }
            }
            catch (Exception ex)
            {
                CurrentContent = $"Ошибка при чтении файла: {ex.Message}";
            }
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly System.Action _execute;

        public RelayCommand(System.Action execute) => _execute = execute;

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => _execute();

        public event EventHandler? CanExecuteChanged;
    }
}
