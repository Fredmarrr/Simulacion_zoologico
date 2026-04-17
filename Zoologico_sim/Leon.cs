public class Leon : Animal
{
    public Leon(string nombre_an, string genero, int edad, int nivelAgresividad) : base(nombre_an, genero, "Leon","Arido", edad, nivelAgresividad)
    {  }
    /// <summary>
    /// Leon ruge 
    /// </summary>
    public override void HacerSonido()
    {
        Console.WriteLine($"\n{Nombre_an} ruge fuertemente: ¡ROAAAR!");
    }
    /// <summary>
    /// Leon hace sus necesidades
    /// </summary>
    public override void HacerNecesidad()
    {
        base.HacerNecesidad();
        Console.WriteLine("\nHacer sus necesidades");
    }
    /// <summary>
    /// Muestra informacion heredada de la clase padre e informacion extra del animal
    /// </summary>
    public override void Mostrar()
    {
        base.Mostrar();
        Console.WriteLine("\nDato extra: Es el rey de la selva.");
    }

}