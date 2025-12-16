**AthleticSystem**

**Sistema simples de cadastro de alunos de academia, desenvolvido em C# (WinForms) com MySQL, utilizando tabelas relacionadas e stored procedures.**

**🧾 Funcionalidades**

    Login de usuário

    Cadastro de alunos

    Listagem e busca de alunos

    Alteração de dados

    Exclusão de alunos

    Associação de aluno a um plano

__________________________________________________________________________________

**🗄️ Banco de Dados**

**  O sistema utiliza MySQL com as seguintes tabelas:**

    usuarios – controle de login

    planos – planos da academia

    alunos – dados dos alunos

    As tabelas são relacionadas por chave estrangeira.

__________________________________________________________________________________

**⚙️ Tecnologias Utilizadas**

      C# (Windows Forms)

      MySQL

      MySQL Workbench

      Stored Procedures

__________________________________________________________________________________

**🔄 Stored Procedures**

    sp_insereAluno

    sp_listaAlunos

    sp_alteraAluno

    sp_removeAluno

    sp_consultaLogin

__________________________________________________________________________________

**▶️ Como Executar**

      Criar o banco de dados no MySQL

      Executar os scripts das tabelas e stored procedures

      Configurar a string de conexão no projeto

      Executar o projeto no Visual Studio

__________________________________________________________________________________

**📚 Observação**

      Projeto desenvolvido para fins acadêmicos, seguindo os requisitos da disciplina.
