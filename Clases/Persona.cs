using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gente
{
    public class Persona
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int Edad { get; set; }

        public Persona(string nombre, string apellido, int edad)
        {
            Nombre = nombre;
            Apellido = apellido;
            Edad = edad;
        }

        public void Saludar()
        {
            Console.WriteLine("------ Usuario ------");
            Console.WriteLine($"¡Hola! Soy {Nombre} {Apellido} y tengo {Edad} años.");
            Console.WriteLine("----------------------");
        }
    }
}
