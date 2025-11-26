using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho
{
    public class Pagamento
    {
        public UInt64 Id {get; set;}
        public DateTime Vencimento { get; set; }
        public DateTime DataPagamento { get; set; }
        public Decimal MultaAtraso { get; private set; }
        public UInt64 CompraId { get; set; }  
        public Compra Compra { get; set; }

        public void CalcularMulta()
        {
            if (DataPagamento > Vencimento)
            {
                Decimal valorCompra = Compra.CalcularTotal();
                Int32 mesesAtraso = (DataPagamento.Year - Vencimento.Year) * 12 + DataPagamento.Month - Vencimento.Month;

                if (mesesAtraso > 0)
                {
                    MultaAtraso = valorCompra * 0.02m * mesesAtraso;
                }
                else
                {
                    MultaAtraso = 0;
                }
            }
        }
        public Decimal CalcularTotalMulta()
        {
            CalcularMulta();
            return Compra.CalcularTotal() + MultaAtraso;
        }
    }
}
