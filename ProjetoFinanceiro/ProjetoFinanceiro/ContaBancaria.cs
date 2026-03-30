using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinanceiro
{
    public class ContaBancaria
    {
        public decimal Saldo { get; set; }
        public Cliente Titular { get; set; }
        public ContaBancaria(decimal saldo)
        {
            Saldo = saldo;
            
        }

    }
}
