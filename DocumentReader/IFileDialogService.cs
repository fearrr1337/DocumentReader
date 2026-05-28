using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentReader
{
    public interface IFileDialogService
    {
        Task<string?> OpenFileDialogAsync(string title);
    }
}
