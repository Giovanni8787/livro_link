using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Livraria_Cidade
{
    public partial class Pedido : Form
    {
        public Pedido()
        {
            InitializeComponent();
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                //inserindo dados no banco de dados
                string sql = "insert into tbPedido(tipoPizza,valorPizza,valorOpcao,valorTotal) values(@pizza,@vpizza,@vopcao,@total)";
                MySqlCommand cmd = new MySqlCommand(sql, con.ConnectarBD());
                cmd.Parameters.Add("@pizza", MySqlDbType.Text).Value = cmbTiposLivros.Text;
                cmd.Parameters.Add("@vpizza", MySqlDbType.Text).Value = txtValorLivro.Text;
                cmd.Parameters.Add("@vopcao", MySqlDbType.Text).Value = txtValorOpcionais.Text;
                cmd.Parameters.Add("@total", MySqlDbType.Text).Value = txtPagar.Text;
                cmd.ExecuteNonQuery();

                MessageBox.Show("Dados cadastrados com Sucesso !!!");
                cmbTamanhoPizza.Text = "";
                txtValorPizza.Text = "";
                txtValorOpcionais.Text = "";
                txtValorPagar.Text = "";
                cmbTamanhoPizza.Focus();
                con.DesConnectarBD();

            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message);
            }
        }
    }
}
    }
}
