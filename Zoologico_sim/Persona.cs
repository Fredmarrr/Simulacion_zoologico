using System;

public abstract class Persona
{
    private string? _nombre;
    private int _edad;

    public Persona(string nombre, int edad)
    {
        Nombre = nombre;
        Edad = edad;
    }

    public string? Nombre
    {
        get => _nombre;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Error: La persona debe tener un nombre.");
            }
            _nombre = value.Trim();
        }
    }

    public int Edad
    {
        get => _edad;
        private set
        {
            if (value < 0 || value > 120)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Error: Excede la edad permitida para una persona.");
            }
            _edad = value;
        }
    }
    /// <summary>
    /// Muestra informacion de persona
    /// </summary>
    public virtual void MostrarInfo()
    {
        Console.WriteLine($"Nombre: {Nombre} | Edad: {Edad} años");
    }
}