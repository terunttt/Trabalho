using System;
using Microsoft.EntityFrameworkCore;

namespace Trabalho
{
    public class ProdutoRepository
    {
        public static void SaveOrUpdate(Produto produto)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    // Se vier Categoria preenchida, anexa a categoria existente para evitar INSERT
                    if (produto.Categoria != null)
                    {
                        if (produto.Categoria.Id != 0)
                        {
                            dbContext.Categorias.Attach(produto.Categoria);
                        }
                        else
                        {
                            // categoria sem Id válido -> não salvar junto
                            produto.Categoria = null;
                        }
                    }

                    if (produto.Id == 0)
                    {
                        dbContext.Produtos.Add(produto);
                    }
                    else
                    {
                        dbContext.Entry(produto).State = EntityState.Modified;
                    }
                    dbContext.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static Produto? FindById(UInt64 id)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Produtos.Find(id);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<Produto> FindAll()
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Produtos.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static List<Produto> FindAllWithCategoria()
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Produtos.Include("Categoria").ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static void Delete(Produto produto)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    dbContext.Attach(produto);
                    dbContext.Produtos.Remove(produto);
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