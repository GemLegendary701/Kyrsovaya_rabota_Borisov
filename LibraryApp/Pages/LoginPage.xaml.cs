using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using LibraryApp.Models;

namespace LibraryApp.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private static string ComputeSha256(string input)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(input);
                byte[] hash = sha.ComputeHash(bytes);
                return Convert.ToHexString(hash).ToLowerInvariant();
            }
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль.");
                return;
            }

            string passwordHash = ComputeSha256(password);

            using (var db = new LibraryContext())
            {
                var librarian = db.Librarians.FirstOrDefault(l => l.Login == login);
                if (librarian == null)
                {
                    MessageBox.Show("Сотрудник с таким логином не найден.");
                    return;
                }

                if (librarian.PasswordHash != passwordHash)
                {
                    MessageBox.Show("Неверный логин или пароль.");
                    return;
                }

                CurrentUser.Id = librarian.Id;
                CurrentUser.FullName = librarian.FullName;
                CurrentUser.Login = librarian.Login;
                CurrentUser.Role = librarian.Role;
            }

            NavigationService.Navigate(new BooksPage());
        }
    }
}