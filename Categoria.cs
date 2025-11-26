using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho
{
    public class Categoria
    {
        public UInt64 Id { get; set; }
        public String Nome { get; set; }

        public override String ToString()
        {
            return Nome ?? String.Empty;
        }
        // public List<Produto> Produtos { get; set; } = new List<Produto>();
    }
}
