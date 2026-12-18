using crud_praticaEF.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crud_praticaEF.Data
{
    public class AppDbContext : DbContext 
    {

        public DbSet<Cliente> Clientes {  get; set; }
     
        public DbSet<Pedido> Pedidos { get; set; }

        public DbSet<IteamPedido> iteamPedidos { get; set; }



        protected override void 
            OnConfiguring(DbContextOptionsBuilder options)
        {

            options.UseSqlServer("Server=(localdb)\\mssqllocaldb;" +
                                                    "Database=SistemacomercialEF;" +
                                                    "Integrated Security=True;" +
                                                    "TrustServerCertificate=True;");

        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pedido>()
                  .Property(p => p.Valor)
                  .HasPrecision(10, 2);


            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.Email)
                .IsUnique();

            modelBuilder.Entity<Pedido>()
                .Property(p => p.status)
                .HasConversion<string>()
                .HasMaxLength(12)
                .IsRequired();
        }
    }
}
