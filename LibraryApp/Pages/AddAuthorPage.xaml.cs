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
    public partial class AddAuthorPage : Page
    {
        public AddAuthorPage()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Недостаточно прав для добавления автора.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО автора.");
                return;
            }

            using (var db = new LibraryContext())
            {
                if (db.Authors.Any(a => a.FullName == txtFullName.Text))
                {
                    MessageBox.Show("Автор с таким ФИО уже существует.");
                    return;
                }

                db.Authors.Add(new Author { FullName = txtFullName.Text });
                db.SaveChanges();
            }

            MessageBox.Show("Автор успешно добавлен.");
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