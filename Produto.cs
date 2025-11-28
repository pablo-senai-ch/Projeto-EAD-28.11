using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;

namespace atividade_EAD_28._11
{
    public class Produto
    {
        public string nome { get; set; }
        public double preco { get; set; }
        public int quantidade { get; set; }

        public double CalcularTotal()
        {
            return quantidade * preco;
        }
    }
}