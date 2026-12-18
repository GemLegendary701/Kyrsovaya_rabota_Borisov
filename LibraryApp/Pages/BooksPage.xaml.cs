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
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Pages
{
    public partial class BooksPage : Page
    {
        public BooksPage()
        {
            InitializeComponent();
            IsVisibleChanged += BooksPage_IsVisibleChanged;

            if (!CurrentUser.IsAdmin)
            {
                btnAddBook.Visibility = Visibility.Collapsed;
                btnLoadBooks.Visibility = Visibility.Collapsed;
                btnGoToReports.Visibility = Visibility.Collapsed;
            }

            LoadGenres();
            LoadYears();
            LoadBooks();
        }

        private void BooksPage_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if ((bool)e.NewValue)
            {
                LoadBooks();
            }
        }

        private void LoadGenres()
        {
            using (var db = new LibraryContext())
            {
                var genres = db.Genres.ToList();
                genres.Insert(0, new Genre { Id = 0, Name = "Все жанры" });
                cmbGenre.ItemsSource = genres;
                cmbGenre.SelectedIndex = 0;
            }
        }

        private void LoadYears()
        {
            using (var db = new LibraryContext())
            {
                var years = db.Books
                    .Where(b => b.Year != null)
                    .Select(b => b.Year.Value)
                    .Distinct()
                    .OrderByDescending(y => y)
                    .ToList();

                cmbYear.ItemsSource = years;
                cmbYear.SelectedIndex = -1;
            }
        }

        private void LoadBooks()
        {
            using (var db = new LibraryContext())
            {
                var query = db.Books
                    .Include(b => b.Authors)
                    .Include(b => b.Loans)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    string search = txtSearch.Text.Trim();
                    query = query.Where(b =>
                        b.Title.Contains(search) ||
                        b.Authors.Any(a => a.FullName.Contains(search)));
                }

                if (cmbGenre.SelectedItem is Genre selectedGenre && selectedGenre.Id != 0)
                {
                    query = query.Where(b => b.GenreId == selectedGenre.Id);
                }

                if (cmbYear.SelectedItem is int selectedYear)
                {
                    query = query.Where(b => b.Year == selectedYear);
                }

                var books = query.ToList();

                foreach (var b in books)
                {
                    b.AvailableCount = b.Quantity - b.Loans
                        .Where(l => l.ReturnDate == null)
                        .Sum(l => l.Quantity);
                }

                if (chkOnlyAvailable.IsChecked == true)
                {
                    books = books.Where(b => b.AvailableCount > 0).ToList();
                }

                lvBooks.ItemsSource = books;
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadBooks();
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private void btnResetFilter_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            cmbGenre.SelectedIndex = 0;
            cmbYear.SelectedIndex = -1;
            chkOnlyAvailable.IsChecked = false;
            LoadBooks();
        }

        private void btnLoadBooks_Click(object sender, RoutedEventArgs e)
        {
            LoadBooks();
        }

        private void btnAddBook_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddBookPage());
        }

        private void btnIssueBook_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new IssueBookPage());
        }

        private void btnGoToReaders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ReadersPage());
        }

        private void btnGoToLoans_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoansPage());
        }

        private void btnGoToReports_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ReportsPage());
        }
    }
}