using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova
{
    public abstract class Funcionario
    {
        public string Nome { get; set; }

        private string CPF { get; set; }

        private int Registro { get; set; }
        
        private float Salario { get; set; }

        public void Baterponto()
        {
            Console.WriteLine("Ponto batido")
        }
        public void ReceberPagamento()
        {
            Console.WriteLIne("Pagamento recebido")
        }
        public abstract void CalcularBonificador()
        {
            Console.WriteLine("Calculado")
        }

    }
}