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
    public partial class AddReaderPage : Page
    {
        public AddReaderPage()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Недостаточно прав для добавления читателя.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtTicket.Text))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            using (var db = new LibraryContext())
            {
                if (db.Readers.Any(r => r.TicketNumber == txtTicket.Text))
                {
                    MessageBox.Show("Читатель с таким номером билета уже существует");
                    return;
                }

                var newReader = new Reader
                {
                    FullName = txtFullName.Text,
                    TicketNumber = txtTicket.Text
                };

                db.Readers.Add(newReader);
                db.SaveChanges();
            }

            MessageBox.Show("Читатель добавлен");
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