using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Trabalho
{
    public class Repository : DbContext

    {
        private static readonly String _connectionParams = @"server=127.0.0.1;port=3307;uid=root;pwd=;database=trabalho";

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Credencial> Credenciais { get; set; }
        public DbSet<Vendedor> Vendedores { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Compra> Compras { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Item> Itens { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Pagamento> Pagamentos { get; set; }


        private void AdicionarAdministradorPadrao()
        {
            if (!Usuarios.Any())
            {
                var credencialPadrao = new Credencial
                {
                    Nome = "admin",
                    Senha = "admin",
                    Cargo = "Gerente",
                };

                var usuarioPadrao = new Usuario()
                {
                    Nome = "Admin",
                    Email = "admin@mail.com",
                    Credencial = credencialPadrao
                };

                Usuarios.Add(usuarioPadrao);
                SaveChanges();
            }
        }


        public Repository()
        {
          
            Database.EnsureCreated();

         
            if (!Usuarios.Any())
            {
                AdicionarAdministradorPadrao();
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseMySQL(_connectionParams);
        }
    }
}
