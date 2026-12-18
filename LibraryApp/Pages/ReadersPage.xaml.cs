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
    public partial class ReadersPage : Page
    {
        public ReadersPage()
        {
            InitializeComponent();

            if (!CurrentUser.IsAdmin)
            {
                btnAddReader.Visibility = Visibility.Collapsed;
                btnDeleteReader.Visibility = Visibility.Collapsed;
            }

            LoadReaders();
        }

        private void LoadReaders()
        {
            using (var db = new LibraryContext())
            {
                var query = db.Readers.AsQueryable();

                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    string search = txtSearch.Text.Trim();
                    query = query.Where(r =>
                        r.FullName.Contains(search) ||
                        r.TicketNumber.Contains(search));
                }

                lvReaders.ItemsSource = query.ToList();
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadReaders();
        }

        private void btnAddReader_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddReaderPage());
        }

        private void btnDeleteReader_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Недостаточно прав для удаления читателя.");
                return;
            }

            if (lvReaders.SelectedItem == null)
            {
                MessageBox.Show("Выберите читателя из списка.");
                return;
            }

            var selectedReader = (Reader)lvReaders.SelectedItem;

            using (var db = new LibraryContext())
            {
                bool hasActive = db.Loans.Any(l => l.ReaderId == selectedReader.Id && l.ReturnDate == null);
                if (hasActive)
                {
                    MessageBox.Show("Нельзя удалить читателя: есть активные выдачи.");
                    return;
                }

                var readerLoans = db.Loans.Where(l => l.ReaderId == selectedReader.Id).ToList();
                db.Loans.RemoveRange(readerLoans);
                var readerToDelete = db.Readers.FirstOrDefault(r => r.Id == selectedReader.Id);
                if (readerToDelete != null)
                {
                    db.Readers.Remove(readerToDelete);
                }

                db.SaveChanges();
            }

            MessageBox.Show("Читатель удалён.");
            LoadReaders();
        }

        private void btnGoToBooks_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new BooksPage());
        }
    }
}