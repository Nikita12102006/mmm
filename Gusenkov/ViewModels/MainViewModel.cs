using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gusenkov.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gusenkov.ViewModels
{
    public partial class MainViewModel:ViewModelBase
    {
        private readonly Pm0126Context _context;

        [ObservableProperty] private User? currentUser;
        [ObservableProperty] private User? selectedUser;
        [ObservableProperty] private string? poiskText;
        [ObservableProperty] private bool sostoanieSort = true;
        [ObservableProperty] private ObservableCollection<Book> books = new();

        [RelayCommand]
        public void Load()
        {
            var quary = _context.Books.Include(x=>x.IdGenreNavigation).AsQueryable();
            if (!string.IsNullOrWhiteSpace(PoiskText))
            {
                quary = quary.Where(x=>x.Author.Contains(PoiskText)|| x.Title.Contains(PoiskText));
            }
            if (sostoanieSort)
            {
                quary = quary.OrderBy(x => x.Title);
            }
            else
            {
                quary = quary.OrderByDescending(x => x.Title);
            }
            Books.Clear();
            foreach (var book in quary)
            {
                Books.Add(book);
            }
        }

        partial void OnPoiskTextChanged(string? value)=>Load();

        [RelayCommand]
        private void Sort()
        {
            SostoanieSort = !SostoanieSort;
            Load();
        }

        public MainViewModel(Pm0126Context context, User? currentUser)
        {
            _context = context;
            CurrentUser = currentUser;
            Load();
        }

        [RelayCommand]
        public void NavigationLogin()
        {
            MainWindowViewModel.Instance!.PageSwitcher = new LoginViewModel(_context);

        }

    }
}
