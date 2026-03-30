using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pyatnashki.Core.Model
{
    public partial class PyatnashkiModel: ObservableObject
    {
        [ObservableProperty]
        private int _tsiphra;
        [ObservableProperty]
        private int _NomerPYat;

        [ObservableProperty]
        private bool _IsFree;

        [ObservableProperty]
        private bool _IsCanMove;
    }
}
