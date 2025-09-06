using Examen_Castro_L.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_Castro_L.Context
{
    public class Futbolistacontext: DbContext
    {
        public DbSet<Futbolista> Futbolistas { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //WINDOWS AUTHENTICATION
            //"Server=PC7_LAB1\\SQLEXPRESS;Database=ArticulosDB;Trusted_Connection=True;TrustServerCertificate=True;");

            //SQL SERVER AUTHENTICATION
            optionsBuilder.UseSqlServer("Server=DESKTOP-JKLETKU\\SQLEXPRESS;database=Futbolista;trusted_connection=true;trustserverCertificate=true;");
        }

    }
}
