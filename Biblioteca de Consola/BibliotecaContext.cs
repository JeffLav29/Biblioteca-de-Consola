using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca_de_Consola
{
    internal class BibliotecaContext : DbContext
    {
        public DbSet<Libro> Libros {  get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
