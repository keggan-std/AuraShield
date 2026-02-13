using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuraShield.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        public string WelcomeMessage { get; set; } = "Hello, AuraShield!";

        public MainViewModel()
        {
            // Constructor for MainViewModel
        }
    }
}
