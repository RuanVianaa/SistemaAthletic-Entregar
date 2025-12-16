using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCadastro
{
     class Aluno
    {
        int ID;
        string nome;
        string CPF;
        string telefone;
        int plano;

        public int ID1 { get => ID; set => ID = value; }
        public string Nome { get => nome; set => nome = value; }
        public string CPF1 { get => CPF; set => CPF = value; }
        public string Telefone { get => telefone; set => telefone = value; }
        public int Plano { get => plano; set => plano = value; }
    }
}
