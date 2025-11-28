using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace atividade_EAD_28._11
{
    public class Aluno
    {
        public string Nome  { get; set; }

        public double Nota1 { get; set; }

        public double Nota2 { get; set; }

    public void CalcularMedia()
        {
         double media = ( Nota1 + Nota2) / 2;
         if(media >= 7)
            {
                Console.WriteLine("Aprovado");
            }
            else if (media >= 5)
            {
                Console.WriteLine("Recuperação");
            }
            else
            {
                Console.WriteLine("Reprovado");
            }
        }
} }