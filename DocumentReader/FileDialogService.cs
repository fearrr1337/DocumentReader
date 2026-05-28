using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentReader
{
    public class FileDialogService : IFileDialogService
    {
        public async Task<string?> OpenFileDialogAsync(string title)
        {
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desctop)
            {
                var topLevel = Avalonia.Controls.TopLevel.GetTopLevel(desctop.MainWindow);

                if (topLevel == null) return null;

                var options = new FilePickerOpenOptions
                {
                    Title = title,
                    AllowMultiple = false
                };

                var files = await topLevel.StorageProvider.OpenFilePickerAsync(options);

                return files.FirstOrDefault()?.Path.LocalPath;
            }

            return null;
        }
    }
}
