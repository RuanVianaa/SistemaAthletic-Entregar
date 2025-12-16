using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace SistemaCadastro
{
    public partial class Sistema : Form
    {
        int idAlterar;

        public Sistema()
        {
            InitializeComponent();
            
        }
        
        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnCadastra_Click(object sender, EventArgs e)
        {
            marcador.Height = btnCadastra.Height;
            marcador.Top = btnCadastra.Top;
            tabControl1.SelectedTab = tabControl1.TabPages[0];
        }
        

        private void btnBusca_Click(object sender, EventArgs e)
        {
            marcador.Height = btnBusca.Height;
            marcador.Top = btnBusca.Top;
            tabControl1.SelectedTab = tabControl1.TabPages[1];
        }







        private void Sistema_Load(object sender, EventArgs e)
        {
            listaAlunos();
		}

        void listaAlunos()
        {
            ConectaBanco con = new ConectaBanco();
            dgAlunos.DataSource = con.listaAlunos();
			dgAlunos.Columns["idaluno"].Visible = false;
		}


		private void txtBusca_TextChanged(object sender, EventArgs e)
        {
            (dgAlunos.DataSource as DataTable).DefaultView.RowFilter = 
                string.Format("nome LIKE '%{0}%'", txtBusca.Text);
        }

        private void btnRemoveBanda_Click(object sender, EventArgs e)
        {
            int linha = dgAlunos.CurrentRow.Index;
            int idRemoveAluno = Convert.ToInt32(dgAlunos.Rows[linha].Cells["idaluno"].Value);
            DialogResult resp = MessageBox.Show("Confirma a exclusão do aluno?", "Remove Aluno", MessageBoxButtons.OKCancel);
            if (resp == DialogResult.OK)
            {
                ConectaBanco con = new ConectaBanco();
                bool retorno = con.deletaAluno(idRemoveAluno);
                if (retorno == true)
                {
                    MessageBox.Show("Aluno excluído com sucesso!");
                    listaAlunos();
                }//fim if retorno true
                else
                    MessageBox.Show(con.mensagem);
            }//fim if ok cancela 
            else
                MessageBox.Show("Exclusão cancelada");
		}

		private void btnAlterar_Click(object sender, EventArgs e)
		{
			int linha = dgAlunos.CurrentRow.Index;

			idAlterar = Convert.ToInt32(
			dgAlunos.Rows[linha].Cells["idaluno"].Value.ToString());
			txtAlteraNome.Text = dgAlunos.Rows[linha].Cells["nome"].Value.ToString();
			txtAlteraCpf.Text = dgAlunos.Rows[linha].Cells["cpf"].Value.ToString();
			txtAlteraTelefone.Text = dgAlunos.Rows[linha].Cells["telefone"].Value.ToString();
			cbAlteracomboPlano.Text = dgAlunos.Rows[linha].Cells["nome_plano"].Value.ToString();
            tabControl1.SelectedTab = tabAlterar;
		}


		private void btnConfirmaAlteracao_Click(object sender, EventArgs e)
        {
			{
				try
				{
					ConectaBanco con = new ConectaBanco();
					Aluno novoAluno = new Aluno();

					novoAluno.Nome = txtAlteraNome.Text;
					novoAluno.CPF1 = txtAlteraCpf.Text;
					novoAluno.Telefone = txtAlteraTelefone.Text;

					if (cbAlteracomboPlano.SelectedValue != null)
						novoAluno.Plano = Convert.ToInt32(cbAlteracomboPlano.SelectedValue);
					else
						novoAluno.Plano = 1;

					if (con.alteraAluno(novoAluno, idAlterar))
					{
						MessageBox.Show("Alteração realizada com sucesso!");
					}
					else
					{
						MessageBox.Show("Erro do Banco: " + con.mensagem);
					}

					listaAlunos();
				}
				catch (Exception ex)
				{
					MessageBox.Show("Erro no formulário: " + ex.Message);
				}
			}


		}

        private void bntAddGenero_Click(object sender, EventArgs e)
        {
          
        }

        void limpaCampos()
        {
            txtNome.Clear();
            txtCpf.Clear();
            txtTelefone.Clear();
            comboPlano.SelectedIndex = -1;
		}

		private void BtnConfirmaCadastro_Click(object sender, EventArgs e)
		{
			try
			{
				ConectaBanco con = new ConectaBanco();
				Aluno novoAluno = new Aluno();

				novoAluno.Nome = txtNome.Text;
				novoAluno.CPF1 = txtCpf.Text;
				novoAluno.Telefone = txtTelefone.Text;

				if (comboPlano.SelectedValue != null)
					novoAluno.Plano = Convert.ToInt32(comboPlano.SelectedValue);
				else
					novoAluno.Plano = 1;

				if (con.insereAluno(novoAluno))
				{
					MessageBox.Show("Aluno cadastrado com sucesso!");
				}            
				else
				{
					MessageBox.Show("Erro do Banco: " + con.mensagem);
				}
				limpaCampos();
                listaAlunos();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Erro no formulário: " + ex.Message);
			}
		}

		private void label4_Click(object sender, EventArgs e)
        {

        }

        private void cbGenero_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txttelefone_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAlteraNome_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
