using System;
using Microsoft.EntityFrameworkCore;

namespace Trabalho
{
    public class VendedorRepository
    {
        public static void SaveOrUpdate(Vendedor vendedor)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    if (vendedor.Id == 0)
                    {
                        dbContext.Vendedores.Add(vendedor);
                    }
                    else
                    {
                        dbContext.Entry(vendedor).State = EntityState.Modified;
                    }
                    dbContext.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static Vendedor? FindById(UInt64 id)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Vendedores.Find(id);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static Vendedor? FindByIdWithCredencial(UInt64 id)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Vendedores.Include(u => u.Credencial).FirstOrDefault(u => u.Id == id);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<Vendedor> FindAll()
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Vendedores.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<Vendedor> FindAllWithCredencial()
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Vendedores.Include("Credencial").ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
