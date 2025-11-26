using System;
using Microsoft.EntityFrameworkCore;

namespace Trabalho
{
    public class PagamentoRepository
    {
        public static void SaveOrUpdate(Pagamento pagamento)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    if (pagamento.Id == 0)
                    {
                        dbContext.Pagamentos.Add(pagamento);
                    }
                    else
                    {
                        dbContext.Entry(pagamento).State = EntityState.Modified;
                    }
                    dbContext.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static Pagamento? FindById(UInt64 id)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Pagamentos.Find(id);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<Pagamento> FindAll()
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Pagamentos.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static void Delete(Pagamento pagamento)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    dbContext.Attach(pagamento);
                    dbContext.Pagamentos.Remove(pagamento);
                    dbContext.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
