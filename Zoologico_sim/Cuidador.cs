
public class Cuidador : Persona
{
    private string? _numeroEmpleado;
    public Cuidador(string nombre, int edad, string numeroEmpleado)
        : base(nombre, edad)
    {
        NumeroEmpleado = numeroEmpleado;
    }
    public string? NumeroEmpleado
    {
        get => _numeroEmpleado;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Error: Todo cuidador debe tener un número de empleado válido.");
            }
            _numeroEmpleado = value.Trim();
        }
    }
    /// <summary>
    /// Cuidador alimenta a animal
    /// </summary>
    /// <param name="animal"></param>
    public void Alimentar(Animal animal)
    {
        Console.WriteLine($"\n[Staff] El cuidador {Nombre} (ID: {NumeroEmpleado}) se acerca al recinto...");
        Console.WriteLine($"Le sirve su comida a {animal.Nombre_an} el {animal.Especie}.");
        animal.Comer();
    }
    /// <summary>
    /// Muestra informacion heredada de la clase padre e informacion extra de la persona
    /// </summary>
    public override void MostrarInfo()
    {
        Console.WriteLine("\n--- Ficha de Cuidador ---");
        base.MostrarInfo(); // Imprime Nombre y Edad desde Persona
        Console.WriteLine($"No. de Empleado: {NumeroEmpleado}");
        Console.WriteLine("-------------------------");
    }
}