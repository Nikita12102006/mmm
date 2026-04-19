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
    public partial class LoginViewModel : ViewModelBase
    {
        private readonly Pm0126Context _context;

        public LoginViewModel() : this(new Pm0126Context())
        {

        }

        public LoginViewModel(Pm0126Context context)
        {
            _context = context;
        }

        [ObservableProperty] private string? loginPage = "";
        [ObservableProperty] private string? passwordPage = "";
        [ObservableProperty] private string? errorMessage = "";

        [RelayCommand]
        public void Login()
        {
            try
            {
                var user = _context.Users.FirstOrDefault(x => x.Login == LoginPage && x.Password == PasswordPage);
                var admin = _context.Users.FirstOrDefault(x => x.Login == LoginPage && x.Password == PasswordPage && x.IdRole == 1);
                if (admin != null)
                {
                    MainWindowViewModel.Instance!.LoginUser = admin;
                    MainWindowViewModel.Instance!.PageSwitcher = new AdminViewModel(_context, admin);
                }
                else if (user != null)
                {
                    MainWindowViewModel.Instance!.LoginUser = user;
                    MainWindowViewModel.Instance!.PageSwitcher = new MainViewModel(_context, user);
                }
                else
                {
                    ErrorMessage = "Неверный логин или пароль";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Неизвестная ошибка";
            }

        }
    }
}
