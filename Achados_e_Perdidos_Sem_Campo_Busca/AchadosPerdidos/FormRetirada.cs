using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace AchadosPerdidos
{
    public partial class FormRetirada : Form
    {
        int idItem;

        // construtor vazio, usado pelo designer do Visual Studio
        public FormRetirada()
        {
            InitializeComponent();
        }

        public FormRetirada(int id, string descricao)
        {
            InitializeComponent();
            idItem = id;
            lblItem.Text = "Item: " + descricao;
            txtDataHora.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (txtNome.Text == "" || txtDocumento.Text == "")
            {
                MessageBox.Show("Preencha o nome e o documento!");
                return;
            }

            try
            {
                SqlConnection con = Conexao.Conectar();
                con.Open();

                // 1) grava quem retirou e quando (GETDATE pega a data e hora do servidor)
                string sql1 = "INSERT INTO Retiradas (ItemId, NomeRetirou, Documento, DataRetirada, Observacao) " +
                              "VALUES (@item, @nome, @documento, GETDATE(), @obs)";
                SqlCommand cmd1 = new SqlCommand(sql1, con);
                cmd1.Parameters.AddWithValue("@item", idItem);
                cmd1.Parameters.AddWithValue("@nome", txtNome.Text);
                cmd1.Parameters.AddWithValue("@documento", txtDocumento.Text);
                cmd1.Parameters.AddWithValue("@obs", txtObs.Text);
                cmd1.ExecuteNonQuery();

                // 2) muda o status do item para Retirado
                string sql2 = "UPDATE Itens SET Status = 'Retirado' WHERE Id = @item";
                SqlCommand cmd2 = new SqlCommand(sql2, con);
                cmd2.Parameters.AddWithValue("@item", idItem);
                cmd2.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Retirada registrada!");
                this.Close();
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao registrar: " + erro.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
