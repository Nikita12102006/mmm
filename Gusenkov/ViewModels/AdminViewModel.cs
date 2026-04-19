using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gusenkov.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Gusenkov.ViewModels
{
    public partial class AdminViewModel : ViewModelBase
    {
        private readonly Pm0126Context _context;

        [ObservableProperty] private User? currentUser;
        [ObservableProperty] private User? selectedUser;
        [ObservableProperty] private ObservableCollection<Book> books = new();
        [ObservableProperty] private string? poiskText = string.Empty;
        [ObservableProperty] private bool sostoanieSort = true;
        [ObservableProperty] private Book? selectedBook;

        [RelayCommand]
        public void Load()
        {
            var quary = _context.Books.Include(x => x.IdGenreNavigation).AsQueryable();
            if (!string.IsNullOrWhiteSpace(poiskText))
            {
                quary = quary.Where(x => x.Author.Contains(poiskText) || x.Title.Contains(poiskText));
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

        partial void OnPoiskTextChanged(string? value) => Load();

        [RelayCommand]
        public void Sort()
        {
            SostoanieSort = !SostoanieSort;
            Load();
        }

        [RelayCommand]
        public void NavigationLogin()
        {
            MainWindowViewModel.Instance!.PageSwitcher = new LoginViewModel(_context);
        }
        [RelayCommand]
        public void NavigationAdd()
        {
            MainWindowViewModel.Instance!.PageSwitcher = new AddBookViewModel(_context, currentUser);
        }



        public AdminViewModel(Pm0126Context context, User? currentUser)
        {
            _context = context;
            CurrentUser = currentUser;
            Load();
        }
    }
}
