using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_Castro_L.Models
{
    public class Futbolista
    {
        // Atributos
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id")]
        public int Id { get; set; }

        [Required]
        [Column("Nombre")]
        [MaxLength(100)]
        public string Nombre { get; set; }

        [Required]
        [Column("Posicion")]
        [MaxLength(50)]
        public string Posicion { get; set; }

        [Required]
        [Column("Edad")]
        public int Edad { get; set; }           
        

        [Required]
        [Column("FechaNacimiento")]
        public DateTime FechaNacimiento { get; set; }  

        [Required]
        [Column("ValorMercado", TypeName = "decimal(10,2)")]
        public decimal ValorMercado { get; set; }

        [Required]
        [Column("Nacionalidad")]
        [MaxLength(50)]
        public string Nacionalidad { get; set; }

        [Required]
        [Column("PartidosJugados")]
        public int PartidosJugados { get; set; }

        [Required]
        [Column("Goles")]
        public int Goles { get; set; }


        [Required]
        [Column("Asistencias")]
        public int Asistencias { get; set; }


        public Futbolista(string nombre, string posicion, int edad, DateTime fechaNacimiento, decimal valorMercado, string nacionalidad)
        {
            Nombre = nombre;
            Posicion = posicion;
            Edad = edad;
            FechaNacimiento = fechaNacimiento;
            ValorMercado = valorMercado;
            Nacionalidad = nacionalidad;

            // Cálculos automáticos
            PartidosJugados = edad < 25 ? 20 : 10;
            Goles = posicion.ToLower() == "delantero" ? 15 : 5;
            Asistencias = posicion.ToLower() == "mediocampista" ? 8 : 3;
        }


        public void Imprimir()
        {
            Console.WriteLine($"Id: {Id}");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Posición: {Posicion}");
            Console.WriteLine($"Edad: {Edad}");
            Console.WriteLine($"Fecha de Nacimiento: {FechaNacimiento.ToShortDateString()}");
            Console.WriteLine($"Valor de Mercado: {ValorMercado:C}");
            Console.WriteLine($"Nacionalidad: {Nacionalidad}");
            Console.WriteLine(new string('-', 30));
        }

    }
}

