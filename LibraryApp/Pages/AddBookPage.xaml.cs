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
    public partial class AddBookPage : Page
    {
        public AddBookPage()
        {
            InitializeComponent();
            Loaded += AddBookPage_Loaded;
            txtYear.Text = DateTime.Today.Year.ToString();
        }

        private void AddBookPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadAuthors();
            LoadGenres();
        }

        private void LoadAuthors()
        {
            using (var db = new LibraryContext())
            {
                var query = db.Authors.AsQueryable();
                if (!string.IsNullOrWhiteSpace(txtAuthorSearch.Text))
                {
                    string search = txtAuthorSearch.Text.Trim();
                    query = query.Where(a => a.FullName.Contains(search));
                }
                lvAuthors.ItemsSource = query.ToList();
            }
        }

        private void LoadGenres()
        {
            using (var db = new LibraryContext())
            {
                var query = db.Genres.AsQueryable();
                if (!string.IsNullOrWhiteSpace(txtGenreSearch.Text))
                {
                    string search = txtGenreSearch.Text.Trim();
                    query = query.Where(g => g.Name.Contains(search));
                }
                lvGenres.ItemsSource = query.ToList();
            }
        }

        private void txtAuthorSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadAuthors();
        }

        private void txtGenreSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadGenres();
        }

        private void lvAuthors_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvAuthors.SelectedItem is Author author)
            {
                txtSelectedAuthor.Text = $"Выбран: {author.FullName}";
            }
            else
            {
                txtSelectedAuthor.Text = "Автор не выбран";
            }
        }

        private void lvGenres_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvGenres.SelectedItem is Genre genre)
            {
                txtSelectedGenre.Text = $"Выбран: {genre.Name}";
            }
            else
            {
                txtSelectedGenre.Text = "Жанр не выбран";
            }
        }

        private void btnAddAuthor_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddAuthorPage());
        }

        private void btnAddGenre_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddGenrePage());
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Недостаточно прав для добавления книги.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название книги.");
                return;
            }

            if (lvAuthors.SelectedItem == null)
            {
                MessageBox.Show("Выберите автора.");
                return;
            }

            if (lvGenres.SelectedItem == null)
            {
                MessageBox.Show("Выберите жанр.");
                return;
            }

            int quantity;
            if (!int.TryParse(txtQuantity.Text, out quantity))
            {
                MessageBox.Show("Количество экземпляров должно быть числом.");
                return;
            }

            if (quantity < 0)
            {
                MessageBox.Show("Количество экземпляров должно быть целым положительным числом.");
                return;
            }

            int? year = null;
            if (!string.IsNullOrWhiteSpace(txtYear.Text))
            {
                int y;
                if (!int.TryParse(txtYear.Text, out y))
                {
                    MessageBox.Show("Год должен быть числом.");
                    return;
                }
                year = y;
            }

            var selectedAuthor = (Author)lvAuthors.SelectedItem;
            var selectedGenre = (Genre)lvGenres.SelectedItem;

            using (var db = new LibraryContext())
            {
                var newBook = new Book
                {
                    Title = txtTitle.Text,
                    GenreId = selectedGenre.Id,
                    Year = year,
                    Quantity = quantity
                };

                var author = db.Authors.FirstOrDefault(a => a.Id == selectedAuthor.Id);
                if (author != null)
                {
                    newBook.Authors.Add(author);
                }

                db.Books.Add(newBook);
                db.SaveChanges();
            }

            MessageBox.Show("Книга успешно добавлена.");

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