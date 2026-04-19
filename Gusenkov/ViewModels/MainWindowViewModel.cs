using CommunityToolkit.Mvvm.ComponentModel;
using Gusenkov.Models;

namespace Gusenkov.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private readonly Pm0126Context _context;

        [ObservableProperty] private User? loginUser;
        [ObservableProperty] private ViewModelBase pageSwitcher;
        public static MainWindowViewModel Instance { get; set; }

        public MainWindowViewModel() : this(new Pm0126Context()) { }

        public MainWindowViewModel(Pm0126Context context)
        {
            _context = context;
            Instance = this;
            PageSwitcher = new LoginViewModel(_context);
        }
    }
}
