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
    public partial class LoansPage : Page
    {
        public LoansPage()
        {
            InitializeComponent();
            LoadLoans();
        }

        private void LoadLoans()
        {
            using (var db = new LibraryContext())
            {
                var query = db.Loans
                    .Include(l => l.Book)
                    .Include(l => l.Reader)
                    .Include(l => l.Librarian)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    string search = txtSearch.Text.Trim();
                    query = query.Where(l =>
                        l.Book.Title.Contains(search) ||
                        l.Reader.FullName.Contains(search) ||
                        l.Librarian.FullName.Contains(search));
                }

                var loans = query.ToList();
                var today = DateOnly.FromDateTime(DateTime.Today);
                foreach (var loan in loans)
                {
                    loan.IsOverdue = loan.ReturnDate == null && loan.DueDate < today;
                }
                lvLoans.ItemsSource = loans;
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadLoans();
        }

        private void btnLoadLoans_Click(object sender, RoutedEventArgs e)
        {
            LoadLoans();
        }

        private void btnReturnBook_Click(object sender, RoutedEventArgs e)
        {
            if (lvLoans.SelectedItem == null)
            {
                MessageBox.Show("Выберите выдачу из списка, которую хотите вернуть.");
                return;
            }

            var selectedLoan = (Loan)lvLoans.SelectedItem;

            if (selectedLoan.ReturnDate != null)
            {
                MessageBox.Show("Эта книга уже возвращена.");
                return;
            }

            using (var db = new LibraryContext())
            {
                var loanToUpdate = db.Loans.FirstOrDefault(l => l.Id == selectedLoan.Id);

                if (loanToUpdate != null)
                {
                    loanToUpdate.ReturnDate = DateOnly.FromDateTime(DateTime.Today);
                    db.SaveChanges();
                }
            }

            MessageBox.Show("Книга успешно возвращена.");
            LoadLoans();
        }

        private void btnGoToBooks_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new BooksPage());
        }
    }
}