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
    public partial class AddGenrePage : Page
    {
        public AddGenrePage()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Недостаточно прав для добавления жанра.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название жанра.");
                return;
            }

            using (var db = new LibraryContext())
            {
                if (db.Genres.Any(g => g.Name == txtName.Text))
                {
                    MessageBox.Show("Жанр с таким названием уже существует.");
                    return;
                }

                db.Genres.Add(new Genre { Name = txtName.Text });
                db.SaveChanges();
            }

            MessageBox.Show("Жанр успешно добавлен.");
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