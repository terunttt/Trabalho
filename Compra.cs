 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho
{
    public class Compra
    {
        public UInt64 Id { get; set; }
        public UInt64 Numero { get; set; }
        public DateTime Inicio { get; set; }
        public DateTime Efetivacao { get; set; }
        public Decimal Comissao { get; set; }
        public List<Produto> Produtos { get; set; } = new List<Produto>();
        public Estado Estado { get; set; } = Estado.PENDENTE;
        public List<Item> Itens { get; set; } = new List<Item>();
        public Vendedor Vendedor { get; set; }
        public Cliente Cliente { get; set; }
        public List<Pagamento> Pagamentos { get; set; } = new List<Pagamento> ();
       

    public Decimal CalcularTotal()
        {
            Decimal totalCompra = 0;
            foreach ( var Item in Itens)
            {
                totalCompra += Item.CalcularTotal();
            }
            return totalCompra;
        }
        
        
       public Decimal CalcularComissao()
       {
        Decimal totalCompra = CalcularTotal();
            return totalCompra * 0.01m;
       }
    }
}
