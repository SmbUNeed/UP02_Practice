using System;
using System.Collections.Generic;
using System.Text;

namespace Bicycles.ViewModels;

public interface IViewModel
{
    public string? ErrorText { get; set; }
}
