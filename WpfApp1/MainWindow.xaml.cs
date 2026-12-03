
using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnCadastrar_Click(object sender, RoutedEventArgs e)
        {
            MenuPrincipal.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;
            MainFrame.Navigate(new Pages.CadastroPage());
        }

        private void BtnConsultar_Click(object sender, RoutedEventArgs e)
        {
            MenuPrincipal.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;

            MainFrame.Navigate(new Pages.ConsultaPage());
        }

        public void VoltarMenu()
        {
            MainFrame.Content = null;
            MainFrame.Visibility = Visibility.Collapsed;
            MenuPrincipal.Visibility = Visibility.Visible;
        }

        private void BtnEntrada_Click(object sender, RoutedEventArgs e)
        {
            MenuPrincipal.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;
            MainFrame.Navigate(new Pages.EntradaPage());
        }

        private void BtnSaida_Clik(object sender, RoutedEventArgs e)
        {
            MenuPrincipal.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;
            MainFrame.Navigate(new Pages.SaidaPage());
        }
    }
}
