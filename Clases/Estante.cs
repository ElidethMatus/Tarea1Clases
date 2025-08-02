using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Libreria;

namespace Biblioteca
{
    public class Estante
    {
        public int NumeroEstante { get; set; }
        public int CapacidadMaxima { get; set; }
        public List<Libro> LibrosEnEstante { get; set; }

        public Estante(int numero, int capacidad)
        {
            NumeroEstante = numero;
            CapacidadMaxima = capacidad;
            LibrosEnEstante = new List<Libro>();
        }

        public void MostrarContenido()
        {
            Console.WriteLine("------ Sección de Libros ------");
            Console.WriteLine($"\nEstante #{NumeroEstante} - Capacidad: {CapacidadMaxima} libros");
            Console.WriteLine("Libros en el estante:");
            foreach (var libro in LibrosEnEstante)
            {
                libro.MostrarInformacion();
            }
        }
    }
}
