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

namespace DotNetDz3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Phone> phones;
        private Phone tempPhone;
        public MainWindow()
        {
            InitializeComponent();
            phones = new List<Phone>
            {
                new Phone { Company = "Apple", Title = "iPhone 10", Price = 58000 },
                new Phone { Company = "Xiaomi", Title = "Redmi Note 10S", Price = 28000 },
                new Phone { Company = "Apple", Title = "iPhone 12 Pro Max Super IDOL", Price = 158000 },
                new Phone { Company = "Nokia", Title = "Nokia 3310", Price = 800 }

            };
            mainListBox.ItemsSource = phones;
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(modelTextBox.Text) || string.IsNullOrEmpty(companyTextBox.Text))
            {
                MessageBox.Show("Заполните поля Модель и Производитель в правой колонке");
                return;
            }

            if (!decimal.TryParse(priceTextBox.Text, out decimal price))
            {
                MessageBox.Show("Введите корректную цену в поле Цена");
                return;
            }

            phones.Add(new Phone
            {
                Company = companyTextBox.Text,
                Title = modelTextBox.Text,
                Price = Convert.ToDecimal(price)
            });

            mainListBox.Items.Refresh();
            modelTextBox.Clear();
            companyTextBox.Clear();
            priceTextBox.Clear();
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            var selectedPhone = mainListBox.SelectedItem as Phone;

            if (selectedPhone == null)
            {
                MessageBox.Show("Выберите телефон для удаления.");
                return;
            }

            phones.Remove(selectedPhone);
            mainListBox.Items.Refresh();
            modelTextBox.Clear();
            companyTextBox.Clear();
            priceTextBox.Clear();
        }

        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedPhone = mainListBox.SelectedItem as Phone;

            if (selectedPhone != null)
            {
                modelTextBox.Text = selectedPhone.Title;
                companyTextBox.Text = selectedPhone.Company;
                priceTextBox.Text = selectedPhone.Price.ToString();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            tempPhone = mainListBox.SelectedItem as Phone;
            if (tempPhone == null)
            {
                MessageBox.Show("Выберите элемент для редактирования!");
                return;
            }
            modelTextBox.Text = tempPhone.Title;
            companyTextBox.Text = tempPhone.Company;
            priceTextBox.Text = tempPhone.Price.ToString();
            mainListBox.IsEnabled = false;
            ButtonAdd.IsEnabled = false;
            ButtonRemove.IsEnabled = false;
            ButtonEdit.IsEnabled = false;
            ButtonSave.Visibility = Visibility.Visible;
            ButtonCancel.Visibility = Visibility.Visible;
        }

        private void SaveEditButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(modelTextBox.Text) || string.IsNullOrEmpty(companyTextBox.Text))
            {
                MessageBox.Show("Заполните поля Модель и Производитель");
                return;
            }
            if (!decimal.TryParse(priceTextBox.Text, out decimal price))
            {
                MessageBox.Show("Введите корректную цену");
                return;
            }
            tempPhone.Title = modelTextBox.Text;
            tempPhone.Company = companyTextBox.Text;
            tempPhone.Price = price;
            mainListBox.Items.Refresh();
            EndEditing();
        }

        private void CancelEditButton_Click(object sender, RoutedEventArgs e)
        {
            EndEditing();
        }

        private void EndEditing()
        {
            modelTextBox.Text = string.Empty;
            companyTextBox.Text = string.Empty;
            priceTextBox.Text = string.Empty;
            mainListBox.IsEnabled = true;
            ButtonAdd.IsEnabled = true;
            ButtonRemove.IsEnabled = true;
            ButtonEdit.IsEnabled = true;
            ButtonSave.Visibility = Visibility.Collapsed;
            ButtonCancel.Visibility = Visibility.Collapsed;
        }
    }
} 
    
