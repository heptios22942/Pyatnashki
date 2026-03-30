using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pyatnashki.Core.Model;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace Pyatnashki.Core.ViewModel
{
   public partial class PyatnashskiMainVM:ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<PyatnashkiModel> _tsipherki =
            new ObservableCollection<PyatnashkiModel>() { 
                new PyatnashkiModel() { NomerPYat = 1, IsFree = false, IsCanMove = false }, 
                new PyatnashkiModel() { NomerPYat = 2, IsFree = false, IsCanMove = false }, 
                new PyatnashkiModel() { NomerPYat = 3, IsFree = false, IsCanMove = false }, 
                new PyatnashkiModel() { NomerPYat = 4, IsFree = false, IsCanMove = false }, 
                new PyatnashkiModel() { NomerPYat = 5, IsFree = false, IsCanMove = false }, 
                new PyatnashkiModel() { NomerPYat = 6, IsFree = false, IsCanMove = false }, 
                new PyatnashkiModel() { NomerPYat = 7, IsFree = false, IsCanMove = false }, 
                new PyatnashkiModel() { NomerPYat = 8, IsFree = false, IsCanMove = false }, 
                new PyatnashkiModel() { NomerPYat = 9, IsFree = false, IsCanMove = false }, 
                new PyatnashkiModel() { NomerPYat = 10, IsFree = false, IsCanMove = false }, 
                new PyatnashkiModel() { NomerPYat = 11, IsFree = false, IsCanMove = false }, 
                new PyatnashkiModel() { NomerPYat = 12, IsFree = false, IsCanMove = false }, 
                new PyatnashkiModel() { NomerPYat = 13, IsFree = false, IsCanMove = false }, 
                new PyatnashkiModel() { NomerPYat = 14, IsFree = false, IsCanMove = false }, 
                new PyatnashkiModel() { NomerPYat = 15, IsFree = false, IsCanMove = false }, 
                new PyatnashkiModel() { NomerPYat = 16, IsFree = true, IsCanMove = false }
            
            
            };


        public PyatnashskiMainVM()
        {
            DefLoad();
        }
        [RelayCommand]
        public   async void DefLoad()
        {

        }
    }
}
