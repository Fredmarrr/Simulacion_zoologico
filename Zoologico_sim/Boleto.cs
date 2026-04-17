using System;

public class Boleto
{
    private string? _folio;
    private decimal _precio;
    private string? _tipo;
    public Boleto(string folio, Visitante visitante)
    {
        Folio = folio;
        if (visitante.Edad < 12)
        {
            _tipo = "Niño";
            _precio = 50.00m;
        }
        else
        {
            _tipo = "Adulto";
            _precio = 100.00m; 
        }
    }

    public string? Folio
    {
        get => _folio;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Error: El boleto debe tener un folio para ser válido.");
            }
            _folio = value.Trim();
        }
    }
    public decimal Precio => _precio;
    public string? Tipo => _tipo;
    /// <summary>
    /// Imprime toda la informacion del ticket de la entrada al zoologico
    /// </summary>
    /// <param name="v"></param>
    public void ImprimirTicket(Visitante v)
    {
        Console.WriteLine("\n===============================");
        Console.WriteLine("       TICKET DE ENTRADA       ");
        Console.WriteLine("===============================");
        Console.WriteLine($"Folio: {Folio}");
        Console.WriteLine($"Visitante: {v.Nombre}");
        Console.WriteLine($"Tipo: {Tipo}");
        Console.WriteLine($"Precio: ${Precio}");
        Console.WriteLine("===============================");
        Console.WriteLine("  ¡Gracias por su visita!      ");
        Console.WriteLine("===============================");
    }
}