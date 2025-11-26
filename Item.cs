using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho
{
    public class Item
    {
        public UInt32 Id { get; set; }
        public UInt32 Quantidade { get; set; }
        public Decimal PrecoUnitario { get; set; }
        public Decimal Desconto { get; set; }

        
        public UInt64 CompraId { get; set; }
        public Compra Compra { get; set; }

    
        public UInt64 ProdutoId { get; set; }
        public Produto Produto { get; set; }
        //public List<Produto> Pagamentos { get; set; }

        public Decimal CalcularTotal() 
        {
            return Quantidade * PrecoUnitario * (1 - Desconto / 100);
        }
    }
}
