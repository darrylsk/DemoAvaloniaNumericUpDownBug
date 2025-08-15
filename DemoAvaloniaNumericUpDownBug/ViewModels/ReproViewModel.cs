using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace DemoAvaloniaNumericUpDownBug.ViewModels
{
    // C#

    public partial class ReproViewModel : ObservableObject
    {
        // Variant A: non-nullable int (common usage)
        [ObservableProperty] private int _units = 1;

        // Variant B: nullable decimal? (to match NumericUpDown.Value)
        // Toggle this variant for the tests below:
        // [ObservableProperty] private decimal? _units = 1m;
    }
}
