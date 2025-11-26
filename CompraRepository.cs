using System;
using Microsoft.EntityFrameworkCore;

namespace Trabalho
{
    public class CompraRepository
    {
        public static void SaveOrUpdate(Compra compra)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    if (compra.Numero == 0)
                    {
                        dbContext.Compras.Add(compra);
                    }
                    else
                    {
                        dbContext.Entry(compra).State = EntityState.Modified;
                    }
                    dbContext.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static Compra? FindById(UInt64 id)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Compras.Find(id);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<Compra> FindAll()
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Compras.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static void Delete(Compra compra)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    dbContext.Attach(compra);
                    dbContext.Compras.Remove(compra);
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

