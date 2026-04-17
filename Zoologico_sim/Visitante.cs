using System;

public class Visitante : Persona
{
    private double _dineroDisponible;
    public Visitante(string nombre, int edad, double dineroDisponible)
        : base(nombre, edad)
    {
        DineroDisponible = dineroDisponible;
    }
    public double DineroDisponible
    {
        get => _dineroDisponible;
        private set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Error: El dinero disponible de un visitante no puede ser negativo.");
            }
            _dineroDisponible = value;
        }
    }
    /// <summary>
    /// Muestra informacion heredada de la clase padre e informacion extra de la persona
    /// </summary>
    public override void MostrarInfo()
    {
        Console.WriteLine("\n--- Ficha de Visitante ---");
        base.MostrarInfo();
        Console.WriteLine($"Dinero disponible: ${DineroDisponible}");
        Console.WriteLine("--------------------------");
    }
}