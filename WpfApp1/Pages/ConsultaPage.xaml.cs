
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1.Pages
{
    public partial class ConsultaPage : Page
    {
        private List<Produto> produtos;

        public ConsultaPage()
        {
            InitializeComponent();

            CarregarProdutos();
        }

        // Busca os produtos no banco de dados
        private void CarregarProdutos()
        {
            try
            {
                Estoque estoque = new Estoque();

                produtos = estoque.ListarProdutos();

                dgProdutos.ItemsSource = produtos;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao consultar produtos:\n" + ex.Message,
                    "Erro",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Pesquisa pelo nome ou código
        private void BtnPesquisar_Click(object sender, RoutedEventArgs e)
        {
            string pesquisa = txtPesquisa.Text.Trim();

            if (string.IsNullOrWhiteSpace(pesquisa))
            {
                dgProdutos.ItemsSource = produtos;
                return;
            }

            List<Produto> resultado = produtos
                .Where(p =>
                    p.Nome.IndexOf(
                        pesquisa,
                        StringComparison.OrdinalIgnoreCase) >= 0
                    || p.Id.ToString() == pesquisa)
                .ToList();

            dgProdutos.ItemsSource = resultado;

            if (resultado.Count == 0)
            {
                MessageBox.Show(
                    "Produto não encontrado!",
                    "Pesquisa",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void BtnVoltar_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MainWindow janela)
            {
                janela.VoltarMenu();
            }
        }
    }
}
