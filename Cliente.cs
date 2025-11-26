using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho
{
    public class Cliente
    {
        public UInt64 Id { get; set; }
        public String Nome { get; set; }
        public Boolean PodeRealizarNovaCompra { get; set; }

        public List<Compra>Compras { get; set; } = new List<Compra>();

        public Boolean VerificarInadimplencia()
        {
            return PodeRealizarNovaCompra;
        }

        public Cliente() 
        {
            Nome = "Sem Nome";
            PodeRealizarNovaCompra = true;
        }
        
    }
}
