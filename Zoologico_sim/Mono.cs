public class Mono : Animal
{
    public Mono(string nombre_an, string genero, int edad, int nivelAgresividad)
        : base(nombre_an, genero, "Mono", "Tropical", edad, nivelAgresividad)
    { }
    /// <summary>
    /// Mono hace sonido
    /// </summary>
    public override void HacerSonido()
    {
        Console.WriteLine($"\n{Nombre_an} chilla alegremente: ¡Uh uh ah ah!");
    }
    /// <summary>
    /// Mono hace sus necesidades
    /// </summary>
    public override void HacerNecesidad()
    {
        base.HacerNecesidad();
        Console.WriteLine("\nEl mono hace sus necesidades escondido entre los arbustos.");
    }
    /// <summary>
    /// Muestra informacion heredada de la clase padre e informacion extra del animal
    /// </summary>
    public override void Mostrar()
    {
        base.Mostrar();
        Console.WriteLine("\nDato extra: Es un animal muy inteligente, ágil y le encanta balancearse en las ramas.");
    }
}