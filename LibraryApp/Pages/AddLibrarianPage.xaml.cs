using System;
using System.Collections.Generic;
using System.Linq;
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
    public partial class AddLibrarianPage : Page
    {
        public AddLibrarianPage()
        {
            InitializeComponent();
            cmbRole.SelectedIndex = 1;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Недостаточно прав для добавления сотрудника.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Выберите роль.");
                return;
            }

            string role = ((ComboBoxItem)cmbRole.SelectedItem).Content.ToString();

            using (var db = new LibraryContext())
            {
                if (db.Librarians.Any(l => l.Login == txtLogin.Text))
                {
                    MessageBox.Show("Сотрудник с таким логином уже существует.");
                    return;
                }

                db.Librarians.Add(new Librarian
                {
                    FullName = txtFullName.Text,
                    Login = txtLogin.Text,
                    Role = role
                });
                db.SaveChanges();
            }

            MessageBox.Show("Сотрудник успешно добавлен.");
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }
}