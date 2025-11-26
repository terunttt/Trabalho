using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho
{
    public class Produto
    {
        public UInt64 Id { get; set; }
        public String? Nome { get; set; }
        public Decimal Preco { get; set; }
        public UInt32 Estoque { get; set; }
        public UInt32 EstoqueMinimo { get; set; } = 10;
        public Boolean Ativo { get; set; } = true;
        public Categoria Categoria { get; set; }
        public UInt64 CategoriaId { get; set; }
        public List <Item> Itens { get; set; }= new List<Item>();

        public Boolean TemEstoqueSuficiente(UInt32 quantidade) 
        {
            return Estoque >= quantidade;
        }

    }
}
