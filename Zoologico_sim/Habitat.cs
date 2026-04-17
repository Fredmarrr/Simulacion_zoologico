
public class Habitat
{
    private string? _recinto;
    private int _capacidad;
    private int _seguridad;
    private List<Animal> _animals;
    private string? _clima;
    public Habitat(string recinto, string clima, int capacidad, int seguridad)
    {
        Recinto = recinto;
        Capacidad = capacidad;
        Seguridad = seguridad;
        Clima = clima;
        _animals = new List<Animal>();
    }

    public string? Clima
    {
        get => _clima;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Error: Debe asignar un tipo de clima al hábitat.");
            }
            _clima = value.Trim();
        }
    }

    public string? Recinto
    {
        get => _recinto;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Error: Debe haber un recinto o hábitat.");
            }
            _recinto = value.Trim();
        }
    }

    public int Capacidad
    {
        get => _capacidad;
        private set
        {
            if (value < 0 || value > 10)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Excede capacidad permitida (Máximo 10).");
            }
            _capacidad = value;
        }
    }

    public int Seguridad
    {
        get => _seguridad;
        private set
        {
            if (value < 0 || value > 10)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Nivel de seguridad no existe.");
            }
            _seguridad = value;
        }
    }
    /// <summary>
    /// Muestra informacion del habitat y de los de animales que la componen 
    /// </summary>
    public void MostrarInfo()
    {
        Console.WriteLine($"\n--- Inventario de {Recinto} ---");
        Console.WriteLine($"Ocupación: {_animals.Count} / {Capacidad}");
        for (int i = 0; i < _animals.Count; i++)
        {
            var animal = _animals[i];
            animal.Mostrar();
        }
        Console.WriteLine("-------------------------------");
    }
    /// <summary>
    /// Agrega un animal al habitat comprobando su capacidad y si el habitat es apto para el animal
    /// </summary>
    /// <param name="anim"></param>
    /// <exception cref="InvalidOperationException"></exception>
    public void AgregarAnimal(Animal anim)
    {

        if (_animals.Count >= Capacidad)
        {
            throw new InvalidOperationException($"No se puede agregar a {anim.Nombre_an}. El recinto {Recinto} está lleno.");
        }

        if (anim.ClimaRequerido !=Clima)
        {
            throw new InvalidOperationException($"Ingreso rechazado: {anim.Nombre_an} necesita clima '{anim.ClimaRequerido}', pero {Recinto} tiene clima '{Clima}'.");
        }
        _animals.Add(anim);
        Console.WriteLine($"[Éxito] {anim.Nombre_an} ha sido ingresado al recinto {Recinto}.");
    }
}