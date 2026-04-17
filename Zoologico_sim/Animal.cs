public abstract class Animal
{
    private string? _nombre_an;

    private string? _genero;
    private int _edad;
    private string _especie;
    private int _nivelAgresividad;

    private string? _climaRequerido;
    public Animal(string nombre_an, string genero, string especie,string climaRequerido, int edad, int nivelAgresividad)
    {
        Nombre_an = nombre_an;
        Genero = genero;
        Edad = edad;
        Especie = especie;
        NivelAgresividad = nivelAgresividad;
        ClimaRequerido= climaRequerido;
    }

    public string? ClimaRequerido
    {
        get => _climaRequerido;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException($"Error debe esscribir el clima al que debe estar {Especie}.");
            }
            _climaRequerido = value.Trim();
        }
    }
    public string? Nombre_an
    {
        get => _nombre_an;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException($"Error {Especie}: debe tener un nombre para identificarlo.");
            }
            _nombre_an = value.Trim();
        }
    }
    public string? Genero
    {
        get => _genero;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Error crítico: Todo dispositivo debe tener un nombre.");
            }
            _genero = value.Trim();
        }
    }
    public string? Especie
    {
        get => _especie; private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Error crítico: Todo dispositivo debe tener un nombre.");
            }
            _especie = value.Trim();
        }
    }
    public int NivelAgresividad
    {
        get => _nivelAgresividad;
        set
        {
            if (value < 0 || value > 10)
            {
                throw new ArgumentOutOfRangeException(nameof(NivelAgresividad), "Excede nivel permitido");
            }
            _nivelAgresividad = value;
        }
    }
    public int Edad
    {
        get => _edad;
        private set
        {
            if (value < 0 || value > 50)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Excede edad permitida");
            }
            _edad = value;
        }
    }
    /// <summary>
    /// Animal come
    /// </summary>
    public virtual void Comer() { Console.WriteLine($"{Nombre_an} come"); }
    /// <summary>
    /// Animal se mueve
    /// </summary>
    public virtual void Mover() { Console.WriteLine($"{Nombre_an} Mover "); }
    /// <summary>
    /// Animal hace sonido
    /// </summary>
    public virtual void HacerSonido() { Console.WriteLine($"Hacer sonido"); }
    /// <summary>
    /// Animal hace sus necesidades
    /// </summary>
    public virtual void HacerNecesidad() { Console.WriteLine("Hace sus necesidades"); }
    /// <summary>
    /// Muestra informacion animal
    /// </summary>
    public virtual void Mostrar()
    {
        Console.WriteLine($"Nombre:{Nombre_an}\nGenero:{Genero}\nEdad: {Edad}\nEspecie:{Especie}\nClima requerido: {ClimaRequerido}\nNivel de agresividad: {NivelAgresividad}");
    }

}