using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace atividade_EAD_28._11
{
    public class Conta
    {
        public string  NumeroConta { get; set; }
        public double Saldo { get; set; }
        
        public double Saque { get; set; }
        public int Deposito { get; set; }
        public void ExibirSaldo()
        {
        
        if (Saque > Deposito)
            { 
                 Console.WriteLine("Valor indisponivel!");
            }
            else
            {
               Console.WriteLine("Valor sacado!");
            }
        Saldo = Deposito - Saque;
        }
    }
}