using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho
{
    public  class Vendedor : Usuario
    {
        public UInt64 Id { get; set; }
        public UInt32 Matricula { get; set; }
        public List<Compra>  Compras { get; set; } = new List<Compra>();
    }
}
