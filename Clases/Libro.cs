using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria
{
    public class Libro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int AñoPublicacion { get; set; }

        public Libro(string titulo, string autor, int año)
        {
            Titulo = titulo;
            Autor = autor;
            AñoPublicacion = año;
        }

        public void MostrarInformacion()
        {
            Console.WriteLine("------ Libro Disponible ------");
            Console.WriteLine($"Libro: {Titulo}, Autor: {Autor}, Año: {AñoPublicacion}");
            Console.WriteLine("-------------------------------");
        }
    }
}
