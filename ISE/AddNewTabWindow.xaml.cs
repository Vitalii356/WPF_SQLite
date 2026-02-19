using System;
using System.Collections.Generic;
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
    public enum TabKind
    {
        None,
        Table,
        Chart
    }
    public partial class AddNewTabWindow : Window
    {
        public string NameOfTab { get { return nameOfTab.Text; } }
        public TabKind SelectedTabKind { get; private set; } = TabKind.None;
        public AddNewTabWindow()
        {
            InitializeComponent();
        }
        private void confirmNewTab_Click(object sender, RoutedEventArgs e)
        {
            if (TableRadioButton.IsChecked == true)
                SelectedTabKind = TabKind.Table;
            if (ChartRadioButton.IsChecked == true)
                SelectedTabKind = TabKind.Chart;
            if(NameOfTab != "" && SelectedTabKind != TabKind.None)
            {
                this.DialogResult = true;
                this.Close();
            }
                
        }
        private void cancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
