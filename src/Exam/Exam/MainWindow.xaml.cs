using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Exam
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        BookControl bookControl = new BookControl()
        {
            Books = new List<Book>()
        };
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string addJanr = txtBoxJanr.Text;
                string addAuthor = txtBoxAuthor.Text;
                string addName = txtBoxName.Text;
                Book book = new Book()
                {
                    janr = addJanr,
                    author = addAuthor,
                    name = addName
                };
                string Book = addJanr + " " + addAuthor + " " + addName;
                bookControl.Books.Add(book);
                lstBoxBooks.Items.Add(Book);
                txtBoxJanr.Clear();
                txtBoxAuthor.Clear();
                txtBoxName.Clear();
            }
            catch(Exception ex) 
            {
                MessageBox.Show($"Ошибка: {ex}");
            }
        }

        private void btnSort_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                lstBoxBooksSort.Items.Clear();
                BookControl cntrl = new BookControl();
                bookControl.Sort(bookControl.Books);
                int size = bookControl.Books.Count;

                for (int i = 0; i < size; i++)
                {
                    string bookAdd = $"{bookControl.Books[i].janr} {bookControl.Books[i].author} {bookControl.Books[i].name}";
                    lstBoxBooksSort.Items.Add(bookAdd);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex}");
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                BookControl cntrl = new BookControl();
                string[] book = new string[lstBoxBooks.Items.Count];
                for (int i = 0; i < lstBoxBooks.Items.Count; i++)
                {
                    book[i] = (string)lstBoxBooksSort.Items[i];
                }
                cntrl.SaveBook(book);
                MessageBox.Show("Данные успешно сохраненыв файл");
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex}");
            }
        }
    }
}