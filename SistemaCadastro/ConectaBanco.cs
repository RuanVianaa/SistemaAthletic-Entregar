using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace SistemaCadastro
{
    internal class ConectaBanco
    {
        MySqlConnection conexao = new MySqlConnection("Server=mysql-ruan-ifmachado-ruanpabloviana12-c44f.g.aivencloud.com;Port=26925;Database=banco_athleticsystem;Uid=avnadmin;SENHAAQUI;SslMode=REQUIRED;");
        public string mensagem;
        public bool insereAluno(Aluno novoAluno)
        {
            try
            {
                conexao.Open();
                MySqlCommand cmd = new MySqlCommand("sp_insereAluno", conexao);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("p_nome", novoAluno.Nome);
                cmd.Parameters.AddWithValue("p_cpf", novoAluno.CPF1);
                cmd.Parameters.AddWithValue("p_telefone", novoAluno.Telefone);
                cmd.Parameters.AddWithValue("p_fk_plano", novoAluno.Plano);

                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                this.mensagem = ex.Message;
                return false;
            }
            finally
            {
                conexao.Close();
            }
        }//fim insereAluno

        //Não criei o lista planos porque ele ja é fixo como mensal, trimestral e anual

        public bool deletaAluno(int idRemoveAluno)
        {
            MySqlCommand cmd = new MySqlCommand("sp_removeAluno", conexao);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("p_idaluno", idRemoveAluno);
            try
            {
                conexao.Open();
                cmd.ExecuteNonQuery();//executa o comando
                return true;
            }
            catch (MySqlException e)
            {
                mensagem = "Erro" + e.Message;
                return false;
            }
        }//fim deletaAluno

        public bool alteraAluno(Aluno a, int idaluno)
        {
            MySqlCommand cmd = new MySqlCommand("sp_alteraAluno", conexao);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("p_idaluno", idaluno);
            cmd.Parameters.AddWithValue("p_nome", a.Nome);
            cmd.Parameters.AddWithValue("p_cpf", a.CPF1);
            cmd.Parameters.AddWithValue("p_telefone", a.Telefone);
            cmd.Parameters.AddWithValue("p_plano", a.Plano);
        
        try
			{
				conexao.Open();
                cmd.ExecuteNonQuery();
				return true;
            }
			catch (MySqlException e)
			{
                mensagem = "Erro:" + e.Message;
				return false;
			}
			finally
			{
				conexao.Close();
			}
		}//fim atualizar aluno

		public DataTable listaAlunos() 
        {
            MySqlCommand cmd = new MySqlCommand("sp_listaAlunos", conexao);
            cmd.CommandType = CommandType.StoredProcedure;
            try
            { 
                conexao.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable tabela = new DataTable();
                da.Fill(tabela);
                return tabela;
			}//fim try
            catch (MySqlException e)
            {
                mensagem = "Erro" + e.Message;
                return null;
			}
            finally
            {
                conexao.Close();
			}
		}
		public bool verifica(string user, string pass)
		{
			string senhaHash = BibliotecaHash.makeHash(pass);
			MySqlCommand cmd = new MySqlCommand("sp_consultaLogin", conexao);
			cmd.CommandType = CommandType.StoredProcedure;
			cmd.Parameters.AddWithValue("p_usuario", user);
			cmd.Parameters.AddWithValue("p_senha", senhaHash);
			try
			{
				conexao.Open();//abrindo a conexão;
				MySqlDataAdapter da = new MySqlDataAdapter(cmd);
				DataSet ds = new DataSet();// tabela virtual
				da.Fill(ds); //passando os valores consultados para o DataSet
				if (ds.Tables[0].Rows.Count > 0) // verifica se houve retorno
					return true;
				else
					return false;

			}
			catch (MySqlException er)
			{
				mensagem = "Erro" + er.Message;
				return false;
			}
			finally
			{
				conexao.Close();
			}
		}

	}
}
