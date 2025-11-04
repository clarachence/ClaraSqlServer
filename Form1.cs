using System;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ClaraSqlServer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private string GetConnectionString()
        {
            return "Data Source=DESKTOP-NQ4JG3A\\SQLEXPRESS;Initial Catalog=MinhaBaseDeDados;Integrated Security=True;Encrypt=False";
        }

        private void ExecuteNonQuery(string commandText, string successMessage, string errorMessage)
        {
            string connectionString = GetConnectionString();
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(connectionString);
                SqlCommand sqlCommand = new SqlCommand(commandText, con);
                con.Open();
                int rowsAffected = sqlCommand.ExecuteNonQuery();
                MessageBox.Show(successMessage + $" ({rowsAffected} linha(s) afetada(s))", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(errorMessage + ": " + ex.Message, "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con != null)
                    con.Close();
            }
        }

        private void btnCriarTabela(object sender, EventArgs e)
        {
            string cmd = @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Cadastrog' AND xtype='U')
                           CREATE TABLE Cadastrog (
                               ID INT PRIMARY KEY IDENTITY(1,1),
                               Nome VARCHAR(100) NOT NULL,
                               Email VARCHAR(100) UNIQUE
                           )";
            ExecuteNonQuery(cmd, "Tabela 'Cadastrog' criada.", "Erro ao criar tabela");
        }

        private void btnDeletarTabela(object sender, EventArgs e)
        {
            string cmd = "DROP TABLE Cadastrog";
            ExecuteNonQuery(cmd, "Tabela 'Cadastrog' deletada.", "Erro ao deletar tabela");
        }

        private void btnInserirItem(object sender, EventArgs e)
        {
            string cmd = "INSERT INTO Cadastrog(Nome, Email) VALUES ('Aluno Teste', 'aluno@fatec.com.br')";
            ExecuteNonQuery(cmd, "Item inserido.", "Erro ao inserir item");
        }

        private void btnApagarItem(object sender, EventArgs e)
        {
            string cmd = "DELETE FROM Cadastrog WHERE Nome = 'Aluno Teste'";
            ExecuteNonQuery(cmd, "Item(ns) apagado(s).", "Erro ao apagar item");
        }

        private void btnAtualizaItem(object sender, EventArgs e)
        {
            string cmd = "UPDATE Cadastrog SET Nome = 'Aluno Atualizado' WHERE Email = 'aluno@fatec.com.br'";
            ExecuteNonQuery(cmd, "Item(ns) atualizado(s).", "Erro ao atualizar item");
        }

        private void btnPegarItens(object sender, EventArgs e)
        {
            string connectionString = GetConnectionString();
            string cmdText = "SELECT ID, Nome, Email FROM Cadastrog";
            SqlConnection con = null;
            SqlDataReader reader = null;
            string results = "Itens da Tabela Cadastrog:\n\n";

            try
            {
                con = new SqlConnection(connectionString);
                SqlCommand sqlCommand = new SqlCommand(cmdText, con);
                con.Open();
                reader = sqlCommand.ExecuteReader();

                while (reader.Read())
                {
                    results += $"ID: {reader["ID"]}, Nome: {reader["Nome"].ToString().Trim()}, Email: {reader["Email"].ToString().Trim()}\n";
                }

                MessageBox.Show(results, "Pegar Itens", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao ler itens: " + ex.Message, "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (reader != null)
                    reader.Close();
                if (con != null)
                    con.Close();
            }
        }

        private void btnVariaveis(object sender, EventArgs e)
        {
            string connectionString = GetConnectionString();
            string cmdText = "SELECT @@VERSION";
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(connectionString);
                SqlCommand sqlCommand = new SqlCommand(cmdText, con);
                con.Open();
                object version = sqlCommand.ExecuteScalar();
                MessageBox.Show($"Conexão: {connectionString}\n\nVersão SQL:\n{version.ToString()}", "Variáveis", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao pegar variáveis: " + ex.Message, "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con != null)
                    con.Close();
            }
        }
    }
}