using CommunityToolkit.Mvvm.Input;
using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace DocumentReader.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private readonly IFileDialogService _fileDialogService;

        private string? _selectedFilePath;

        public string? SelectedFilePath
        {
            get => _selectedFilePath;
            set
            {
                _selectedFilePath = value;
                OnPropertyChanged(nameof(SelectedFilePath));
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
