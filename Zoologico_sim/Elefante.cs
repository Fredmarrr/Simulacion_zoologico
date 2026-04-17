public class Elefante : Animal
{
    public Elefante(string nombre_an, string genero, int edad, int nivelAgresividad)
        : base(nombre_an, genero, "Elefante", "Sabana", edad, nivelAgresividad)
    { }
    /// <summary>
    /// Elefante hace un sonido
    /// </summary>
    public override void HacerSonido()
    {
        Console.WriteLine($"\n{Nombre_an} barrita fuertemente levantando su trompa: ¡Pruuuuh!");
    }
    /// <summary>
    /// Elefante hace sus necesidades
    /// </summary>
    public override void HacerNecesidad()
    {
        base.HacerNecesidad();
        Console.WriteLine("\nEl elefante deja una cantidad masiva de necesidades en la tierra.");
    }
    /// <summary>
    /// Muestra informacion heredada de la clase padre e informacion extra del animal
    /// </summary>
    public override void Mostrar()
    {
        base.Mostrar();
        Console.WriteLine("\nDato extra: Es el animal terrestre más grande del mundo y posee una memoria excepcional.");
    }
}