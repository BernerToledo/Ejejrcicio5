using System;
using System.Collections.Generic;

public abstract class Persona
{
    public string Nombre { get; set; }

    public Persona(string nombre)
    {
        Nombre = nombre;
    }

    public abstract void MostrarPerfil();
}

public class Estudiante : Persona
{
    public Estudiante(string nombre) : base(nombre) { }

    public override void MostrarPerfil()
    {
        Console.WriteLine($"Estudiante: {Nombre} - Perfil académico.");
    }
}

public class Maestro : Persona
{
    public Maestro(string nombre) : base(nombre) { }

    public override void MostrarPerfil()
    {
        Console.WriteLine($"Maestro: {Nombre} - Perfil docente.");
    }
}

public class Escuela
{
    private readonly List<Persona> personas = new();

    public void AgregarPersona(Persona persona)
    {
        personas.Add(persona);
    }

    public void MostrarPerfiles()
    {
        Console.WriteLine("Perfiles registrados en la escuela:");
        foreach (var persona in personas)
        {
            persona.MostrarPerfil();
        }
    }
}

class Program
{
    static void Main()
    {
        Escuela escuela = new Escuela();

        escuela.AgregarPersona(new Estudiante("Carlos"));
        escuela.AgregarPersona(new Maestro("Profa. Marta"));
        escuela.AgregarPersona(new Estudiante("Lucía"));
        escuela.AgregarPersona(new Maestro("Prof. Pedro"));

        escuela.MostrarPerfiles();

        Console.WriteLine("\nPresione una tecla para salir...");
        Console.ReadKey();
    }
}
