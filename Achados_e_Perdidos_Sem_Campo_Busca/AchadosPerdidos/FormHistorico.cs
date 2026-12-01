using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace AchadosPerdidos
{
    public partial class FormHistorico : Form
    {
        public FormHistorico()
        {
            InitializeComponent();
        }

        private void FormHistorico_Load(object sender, EventArgs e)
        {
            CarregarHistorico("");
        }

        private void CarregarHistorico(string busca)
        {
            try
            {
                SqlConnection con = Conexao.Conectar();
                string sql = "SELECT Retiradas.Id, Itens.Descricao AS Item, Retiradas.NomeRetirou AS RetiradoPor, " +
                             "Retiradas.Documento, Retiradas.DataRetirada, Retiradas.Observacao " +
                             "FROM Retiradas INNER JOIN Itens ON Itens.Id = Retiradas.ItemId " +
                             "WHERE Itens.Descricao LIKE @busca OR Retiradas.NomeRetirou LIKE @busca " +
                             "OR Retiradas.Documento LIKE @busca ORDER BY Retiradas.DataRetirada DESC";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                da.SelectCommand.Parameters.AddWithValue("@busca", "%" + busca + "%");
                DataTable tabela = new DataTable();
                da.Fill(tabela);
                dgvHistorico.DataSource = tabela;
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao consultar: " + erro.Message);
            }
        }

        private void txtBusca_TextChanged(object sender, EventArgs e)
        {
            CarregarHistorico(txtBusca.Text);
        }

        // Apaga a retirada e deixa o item Disponível de novo
        private void btnCancelarRetirada_Click(object sender, EventArgs e)
        {
            if (dgvHistorico.CurrentRow == null)
            {
                MessageBox.Show("Selecione uma retirada!");
                return;
            }

            DialogResult resposta = MessageBox.Show("Cancelar essa retirada?", "Cancelar", MessageBoxButtons.YesNo);
            if (resposta == DialogResult.No)
            {
                return;
            }

            int id = Convert.ToInt32(dgvHistorico.CurrentRow.Cells["Id"].Value);

            try
            {
                SqlConnection con = Conexao.Conectar();
                con.Open();

                string sql1 = "UPDATE Itens SET Status = 'Disponível' WHERE Id = (SELECT ItemId FROM Retiradas WHERE Id = @id)";
                SqlCommand cmd1 = new SqlCommand(sql1, con);
                cmd1.Parameters.AddWithValue("@id", id);
                cmd1.ExecuteNonQuery();

                string sql2 = "DELETE FROM Retiradas WHERE Id = @id";
                SqlCommand cmd2 = new SqlCommand(sql2, con);
                cmd2.Parameters.AddWithValue("@id", id);
                cmd2.ExecuteNonQuery();

                con.Close();
                CarregarHistorico(txtBusca.Text);
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao cancelar: " + erro.Message);
            }
        }
    }
}
