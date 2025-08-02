using System;
using Biblioteca;
using Gente;
using Libreria;
class Program
{
    static void Main(string[] args)
    {
        // Crear libros
        Libro libro1 = new Libro("El Principito", "Antoine de Saint-Exupéry", 1943);
        Libro libro2 = new Libro("Cien años de soledad", "Gabriel García Márquez", 1967);
        Libro libro3 = new Libro("1984", "George Orwell", 1949);

        // Mostrar información de los libros
        Console.WriteLine("Información de los libros:");
        libro1.MostrarInformacion();
        libro2.MostrarInformacion();
        libro3.MostrarInformacion();

        // Crear personas
        Persona persona1 = new Persona("Sofía", "García", 25);
        Persona persona2 = new Persona("Luis", "Pérez", 30);

        // Mostrar saludos
        Console.WriteLine("\nSaludos de las personas:");
        persona1.Saludar();
        persona2.Saludar();

        // Crear estante y agregar libros
        Estante estante1 = new Estante(1, 5);
        estante1.LibrosEnEstante.Add(libro1);
        estante1.LibrosEnEstante.Add(libro2);
        estante1.LibrosEnEstante.Add(libro3);

        // Mostrar contenido del estante
        estante1.MostrarContenido();

        Console.WriteLine("\nPresiona una tecla para salir...");
    }
}