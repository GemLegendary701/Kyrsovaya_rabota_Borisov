using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    public partial class IssueBookPage : Page
    {
        private class CartItem
        {
            public Book Book { get; set; }
            public int Quantity { get; set; }
            public string Title => Book.Title;
        }

        private readonly ObservableCollection<CartItem> _cart = new ObservableCollection<CartItem>();

        public IssueBookPage()
        {
            InitializeComponent();
            lvCart.ItemsSource = _cart;
            dpIssueDate.SelectedDate = DateTime.Today;
            dpDueDate.SelectedDate = DateTime.Today.AddDays(14);
            LoadBooks();
            LoadReaders();
        }

        private void LoadBooks()
        {
            using (var db = new LibraryContext())
            {
                var query = db.Books
                    .Include(b => b.Authors)
                    .Include(b => b.Loans)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(txtBookSearch.Text))
                {
                    string search = txtBookSearch.Text.Trim();
                    query = query.Where(b =>
                        b.Title.Contains(search) ||
                        b.Authors.Any(a => a.FullName.Contains(search)));
                }

                var books = query.ToList();
                foreach (var b in books)
                {
                    int inCart = _cart.Where(c => c.Book.Id == b.Id).Sum(c => c.Quantity);
                    b.AvailableCount = b.Quantity
                        - b.Loans.Where(l => l.ReturnDate == null).Sum(l => l.Quantity)
                        - inCart;
                }

                lvBooks.ItemsSource = books;
            }
        }

        private void LoadReaders()
        {
            using (var db = new LibraryContext())
            {
                var query = db.Readers.AsQueryable();

                if (!string.IsNullOrWhiteSpace(txtReaderSearch.Text))
                {
                    string search = txtReaderSearch.Text.Trim();
                    query = query.Where(r =>
                        r.FullName.Contains(search) ||
                        r.TicketNumber.Contains(search));
                }

                lvReaders.ItemsSource = query.ToList();
            }
        }

        private void RefreshAvailableCounts()
        {
            if (lvBooks.ItemsSource is IEnumerable<Book> books)
            {
                foreach (var b in books)
                {
                    int inCart = _cart.Where(c => c.Book.Id == b.Id).Sum(c => c.Quantity);
                    b.AvailableCount = b.Quantity
                        - b.Loans.Where(l => l.ReturnDate == null).Sum(l => l.Quantity)
                        - inCart;
                }
                lvBooks.Items.Refresh();
            }
        }

        private void txtBookSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadBooks();
        }

        private void txtReaderSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadReaders();
        }

        private void lvBooks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvBooks.SelectedItem is Book selectedBook)
            {
                txtSelectedBook.Text = $"Выбрано: {selectedBook.Title} | Доступно: {selectedBook.AvailableCount}";
            }
            else
            {
                txtSelectedBook.Text = "Книга не выбрана";
            }
        }

        private void lvReaders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvReaders.SelectedItem is Reader selectedReader)
            {
                txtSelectedReader.Text = $"Выбрано: {selectedReader.FullName} ({selectedReader.TicketNumber})";
            }
            else
            {
                txtSelectedReader.Text = "Читатель не выбран";
            }
        }

        private void btnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (lvBooks.SelectedItem == null)
            {
                MessageBox.Show("Выберите книгу из списка");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Количество должно быть положительным числом");
                return;
            }

            var book = (Book)lvBooks.SelectedItem;

            int inCart = _cart.Where(c => c.Book.Id == book.Id).Sum(c => c.Quantity);
            int available = book.Quantity
                - book.Loans.Where(l => l.ReturnDate == null).Sum(l => l.Quantity)
                - inCart;

            if (qty > available)
            {
                MessageBox.Show($"Недостаточно экземпляров: доступно {available}");
                txtQuantity.Text = "1";
                return;
            }

            var existing = _cart.FirstOrDefault(c => c.Book.Id == book.Id);
            if (existing != null)
            {
                existing.Quantity += qty;
            }
            else
            {
                _cart.Add(new CartItem { Book = book, Quantity = qty });
            }

            lvCart.Items.Refresh();
            RefreshAvailableCounts();
            txtQuantity.Text = "1";
        }

        private void btnRemoveFromCart_Click(object sender, RoutedEventArgs e)
        {
            if (lvCart.SelectedItem is CartItem item)
            {
                _cart.Remove(item);
                RefreshAvailableCounts();
            }
            else
            {
                MessageBox.Show("Выберите запись в корзине для удаления");
            }
        }

        private void btnIssue_Click(object sender, RoutedEventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста — добавьте книги");
                return;
            }

            if (lvReaders.SelectedItem == null)
            {
                MessageBox.Show("Выберите читателя");
                return;
            }

            if (dpIssueDate.SelectedDate == null || dpDueDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите даты");
                return;
            }

            DateTime issueDate = dpIssueDate.SelectedDate.Value;
            DateTime dueDate = dpDueDate.SelectedDate.Value;

            if (dueDate <= issueDate)
            {
                MessageBox.Show("Срок возврата должен быть позже даты выдачи");
                return;
            }

            var selectedReader = (Reader)lvReaders.SelectedItem;

            using (var db = new LibraryContext())
            {
                var today = DateOnly.FromDateTime(DateTime.Today);

                bool isDebtor = db.Loans.Any(l =>
                    l.ReaderId == selectedReader.Id &&
                    l.ReturnDate == null &&
                    l.DueDate < today);

                if (isDebtor)
                {
                    MessageBox.Show("Читатель является должником, выдача запрещена.");
                    return;
                }

                foreach (var item in _cart)
                {
                    int active = db.Loans
                        .Where(l => l.BookId == item.Book.Id && l.ReturnDate == null)
                        .Sum(l => l.Quantity);

                    if (active + item.Quantity > item.Book.Quantity)
                    {
                        int available = item.Book.Quantity - active;
                        MessageBox.Show($"Недостаточно экземпляров книги «{item.Book.Title}»: доступно {available}");
                        return;
                    }
                }

                foreach (var item in _cart)
                {
                    db.Loans.Add(new Loan
                    {
                        BookId = item.Book.Id,
                        ReaderId = selectedReader.Id,
                        LibrarianId = CurrentUser.Id,
                        Quantity = item.Quantity,
                        IssueDate = DateOnly.FromDateTime(issueDate),
                        DueDate = DateOnly.FromDateTime(dueDate),
                        ReturnDate = null
                    });
                }

                db.SaveChanges();
            }

            MessageBox.Show("Книги успешно выданы.");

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