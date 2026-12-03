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

namespace lr35_1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Width = 1200;
            button1.IsEnabled = false;
            button1.Visibility = Visibility.Hidden;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Height = 500;
            button2.IsEnabled = false;
            button2.Visibility = Visibility.Hidden;

        }

        private void button3_Click(object sender, RoutedEventArgs e)
        {
            form1.Background = Brushes.IndianRed;
            button3.IsEnabled = false;
            button3.Visibility = Visibility.Hidden;
        }
    }
}
