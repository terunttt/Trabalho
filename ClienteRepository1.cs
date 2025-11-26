using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MySqlX.XDevAPI;

namespace Trabalho
{
    public class ClienteRepository
    {
        public static void SaveOrUpdate(Cliente cliente)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    if (cliente.Id == 0)
                    {
                        dbContext.Clientes.Add(cliente);
                    }
                    else
                    {
                        dbContext.Entry(cliente).State = EntityState.Modified;
                    }
                    dbContext.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static Cliente? FindById(UInt64 id)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Clientes.Find(id);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<Cliente>? FindByParcialName(String nome)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Clientes
                        .Where(c => c.Nome!.Contains(nome))
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<Cliente> FindAll()
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Clientes.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static void Delete(Cliente cliente)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    dbContext.Attach(cliente);
                    dbContext.Clientes.Remove(cliente);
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




