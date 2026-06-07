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

namespace WpfApp3.Pages
{
    /// <summary>
    /// Interaction logic for MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        private MainWindow mainWindow;

        public MainPage(MainWindow mainWindow)
        {
            InitializeComponent();
            this.mainWindow = mainWindow;

            string userName = mainWindow.CurrentUser?.FullName ?? "Гость";
            WelcomeTextBlock.Text = "Добро пожаловать, " + userName;
        }

        private void ProductsButton_Click(object sender, RoutedEventArgs e)
        {
            mainWindow.NavigateToPage(new ProductsPage());
        }

        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            mainWindow.NavigateToPage(new OrderPage());
        }
    }
}
