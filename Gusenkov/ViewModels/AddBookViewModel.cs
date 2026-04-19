using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gusenkov.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gusenkov.ViewModels
{
    public partial class AddBookViewModel:ViewModelBase
    {
        private readonly Pm0126Context _context;

        public AddBookViewModel(Pm0126Context context, User? currentUser)
        {
            _context = context;
            CurrentUser = currentUser;
        }
        [ObservableProperty] private int? id;
        [ObservableProperty] private User currentUser;
        [ObservableProperty] private string? errorMessage;
        [ObservableProperty] private string? _title;
        [ObservableProperty] private int? _idGenre;
        [ObservableProperty] private string? _author;
        [ObservableProperty] private string? _description;
        [ObservableProperty] private int? _price;
        [ObservableProperty] private int? _countShop;
        [ObservableProperty] private int? _countStock;

        [RelayCommand]
        public void Add()
        {
            try
            {
                var book = new Book()
                {
                    Id = Id.Value,
                    Title = Title,
                    IdGenre = IdGenre.Value,
                    Author = Author,
                    Description = Description,
                    Price = Price.Value,
                    CountShop = CountShop.Value,
                    CountStock = CountStock.Value,

                };
                _context.Books.Add(book);
                _context.SaveChanges();
                MainWindowViewModel.Instance!.PageSwitcher = new AdminViewModel(_context, currentUser);
            }
            catch (Exception ex)
            {
                ErrorMessage = "Неизвестная ошибка";
            }
        }
    }
}
