using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ISE
{
    /// <summary>
    /// Interaction logic for AddNewTransactionWindow.xaml
    /// </summary>
    public partial class AddNewTransactionWindow : Window
    {
        private readonly ObservableCollection<Category> categories = [];
        public AddNewTransactionWindow()
        {
            InitializeComponent();
        }
        public void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            categories.Clear();
            if (typeCBox.SelectedItem != null)
            {
                switch ((EntryType)(((ComboBoxItem)(typeCBox.SelectedItem)).Tag))
                {
                    case EntryType.Expense:
                        categories.Add(Category.Food);
                        categories.Add(Category.Subscriptions);
                        categories.Add(Category.Entertainment);
                        categories.Add(Category.Purchases);
                        categories.Add(Category.Health);
                        break;
                    case EntryType.Income:
                        categories.Add(Category.Job); 
                        break;
                    case EntryType.Saving:
                        categories.Add(Category.SavedMoney);
                        break;
                }
            }
            categoryCBox.ItemsSource = categories;
            categoryCBox.SelectedItem = null;
        }
        public void ConfirmTransactionButton_Click(object sender, RoutedEventArgs e)
        {
            if (amountTBox.Text != "" && typeCBox.SelectedItem != null && categoryCBox.SelectedItem != null && dataPicker.SelectedDate != null)
            {
                TransactionModel transactionModel = new()
                {
                    Amount = Convert.ToInt32(amountTBox.Text),
                    EntryType = (EntryType)((ComboBoxItem)(typeCBox.SelectedItem)).Tag,
                    Category = (Category)(categoryCBox.SelectedItem),
                    Date = dataPicker.SelectedDate.Value.Date.ToString("dd.MM.yyyy")
                };
                TransactionRepository.AddTransaction(transactionModel);
                this.DialogResult = true;
                this.Close();
            }
        }
    }
}
