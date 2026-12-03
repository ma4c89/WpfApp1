
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1.Pages
{
    public partial class SaidaPage : Page
    {
        private List<Produto> produtos;

        public SaidaPage()
        {
            InitializeComponent();

            CarregarProdutos();
        }

        private void CarregarProdutos()
        {
            try
            {
                Estoque estoque = new Estoque();

                produtos = estoque.ListarProdutos();

                cbProduto.ItemsSource = produtos;
                cbProduto.DisplayMemberPath = "Nome";
                cbProduto.SelectedValuePath = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao carregar produtos:\n" + ex.Message,
                    "Erro",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnRegistrar_Click(object sender, RoutedEventArgs e)
        {
            if (cbProduto.SelectedValue == null)
            {
                MessageBox.Show("Selecione um produto.");
                return;
            }

            if (!int.TryParse(txtQuantidade.Text.Trim(), out int quantidade)
                || quantidade <= 0)
            {
                MessageBox.Show("Informe uma quantidade válida.");
                return;
            }

            if (cbMotivo.SelectedItem == null)
            {
                MessageBox.Show("Selecione o motivo da saída.");
                return;
            }

            try
            {
                int produtoId = Convert.ToInt32(cbProduto.SelectedValue);

                Estoque estoque = new Estoque();

                estoque.RegistrarSaida(produtoId, quantidade);

                MessageBox.Show(
                    "Saída registrada com sucesso!",
                    "Sucesso",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                txtQuantidade.Clear();
                txtObservacao.Clear();
                cbProduto.SelectedIndex = -1;
                cbMotivo.SelectedIndex = -1;

                CarregarProdutos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao registrar saída:\n" + ex.Message,
                    "Erro",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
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
