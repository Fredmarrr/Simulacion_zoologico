public class Pinguino : Animal
{
    public Pinguino(string nombre_an, string genero, int edad, int nivelAgresividad)
        : base(nombre_an, genero, "Pingüino", "Polar", edad, nivelAgresividad)
    { }
    /// <summary>
    /// Pinguino grazna
    /// </summary>
    public override void HacerSonido()
    {
        Console.WriteLine($"\n{Nombre_an} grazna alegremente: ¡Cuaaak cuaaak!");
    }
    /// <summary>
    /// Hace sus respectivas necesidades
    /// </summary>
    public override void HacerNecesidad()
    {
        base.HacerNecesidad();
        Console.WriteLine("\nEl pingüino ensucia el hielo.");
    }
    /// <summary>
    /// Muestra informacion heredada de la clase padre e informacion extra del animal
    /// </summary>
    public override void Mostrar()
    {
        base.Mostrar();
        Console.WriteLine("\nDato extra: Es un ave increíblemente rápida bajo el agua, pero no puede volar.");
    }
}