using Dapper;
using Microsoft.Data.Sqlite;
using System.Collections;
using System.Collections.ObjectModel;
using System.Data;
using System.Runtime.Serialization.Json;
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

namespace ISE
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        bool isPressed = false;
        private readonly ObservableCollection<TransactionModel> financeEntries = [];
        public MainWindow()
        {
            InitializeComponent();
        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void ExpandButton_Click(object sender, RoutedEventArgs e)
        {
            if (!isPressed)
            {
                SystemCommands.MaximizeWindow(this);
                isPressed = true;
            }
            else
            {
                SystemCommands.RestoreWindow(this);
                isPressed = false;
            }
        }
        private void CollapseButton_Click(object sender, RoutedEventArgs e)
        {
            SystemCommands.MinimizeWindow(this);
        }
        private void AddTabButton_Click(object sender, RoutedEventArgs e)
        {
            AddNewTabWindow tabWindow = new()
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            tabWindow.ShowDialog();
            UIElement? data = null;
            if (tabWindow.DialogResult == true)
            {
                switch (tabWindow.SelectedTabKind)
                {
                    case TabKind.Table:
                        data = CreateTable();
                        break;
                    case TabKind.Chart:
                        data = CreateChart();
                        break;
                }

                tabControl.Items.Add(new TabItem { Header = new TextBlock { Text = tabWindow.NameOfTab }, Content = data });
            }
        }
        private void RefreshTable()
        {
            financeEntries.Clear();
            foreach (UIElement el in treeOfTypes.Items)
            {
                if(el is TreeViewItem tv)
                {
                    foreach(UIElement uI in tv.Items)
                    {
                        if (uI is CheckBox ch && ch.IsChecked == true)
                        {
                            foreach (var tr in TransactionRepository.GetTransactions((Category)ch.Tag))
                            {
                                financeEntries.Add(tr);
                            }
                        }    
                    }
                }
            }
                
        }
        private DataGrid CreateTable()
        {
            DataGrid dataGrid = new()
            {
                ItemsSource = financeEntries,
                CanUserAddRows = false,
                AutoGenerateColumns = true,
                IsReadOnly = true
            };
            RefreshTable();
            return dataGrid;
        }
        private void CategoryChanged(object sender, RoutedEventArgs e) => RefreshTable();
        private DataGrid CreateChart()
        {
            throw new NotImplementedException();
        }
        private void AddTransactionButton_Click(object sender, RoutedEventArgs e)
        {
            AddNewTransactionWindow transactionWindow = new()
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            transactionWindow.ShowDialog();

        }
    }
}