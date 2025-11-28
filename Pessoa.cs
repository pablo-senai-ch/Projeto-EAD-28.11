using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace atividade_EAD_28._11
{
    public class Pessoa
    {
        public string nome { get; set; }
        public int idade { get; set; }

        public void ExibirDados()
        {
            Console.WriteLine("nome " + nome);
            Console.WriteLine("idade " + idade);
        }
    }
}