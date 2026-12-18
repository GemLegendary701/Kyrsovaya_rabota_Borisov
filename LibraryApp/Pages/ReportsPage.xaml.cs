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
    public partial class ReportsPage : Page
    {
        public ReportsPage()
        {
            InitializeComponent();

            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Недостаточно прав для просмотра отчётов.");
                NavigationService?.GoBack();
                return;
            }

            dpFrom.SelectedDate = DateTime.Today.AddMonths(-1);
            dpTo.SelectedDate = DateTime.Today;
            BuildReport();
        }

        private void btnBuild_Click(object sender, RoutedEventArgs e)
        {
            BuildReport();
        }

        private void BuildReport()
        {
            using (var db = new LibraryContext())
            {
                int totalBooks = db.Books.Sum(b => b.Quantity);
                txtTotalBooks.Text = $"Всего экземпляров книг: {totalBooks}";

                var from = dpFrom.SelectedDate.HasValue
                    ? DateOnly.FromDateTime(dpFrom.SelectedDate.Value)
                    : DateOnly.MinValue;
                var to = dpTo.SelectedDate.HasValue
                    ? DateOnly.FromDateTime(dpTo.SelectedDate.Value)
                    : DateOnly.MaxValue;

                var loansInPeriod = db.Loans
                    .Where(l => l.IssueDate >= from && l.IssueDate <= to)
                    .ToList();

                int totalLoans = loansInPeriod.Sum(l => l.Quantity);
                txtTotalLoans.Text = $"Выдач за период: {totalLoans}";

                int activeLoans = db.Loans.Where(l => l.ReturnDate == null).Sum(l => l.Quantity);
                txtActiveLoans.Text = $"Активных выдач: {activeLoans}";

                var today = DateOnly.FromDateTime(DateTime.Today);
                int overdueLoans = db.Loans
                    .Where(l => l.ReturnDate == null && l.DueDate < today)
                    .Sum(l => l.Quantity);
                txtOverdueLoans.Text = $"Просроченных выдач: {overdueLoans}";

                var top = loansInPeriod
                    .GroupBy(l => l.BookId)
                    .Select(g => new
                    {
                        BookId = g.Key,
                        Count = g.Sum(l => l.Quantity)
                    })
                    .OrderByDescending(x => x.Count)
                    .Take(5)
                    .ToList();

                var topBooks = new List<object>();
                foreach (var item in top)
                {
                    var book = db.Books.FirstOrDefault(b => b.Id == item.BookId);
                    if (book != null)
                    {
                        topBooks.Add(new { Title = book.Title, Count = item.Count });
                    }
                }

                lvTopBooks.ItemsSource = topBooks;
            }
        }

        private void btnGoToBooks_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new BooksPage());
        }
    }
}