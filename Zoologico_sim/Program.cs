
try
{
    // Construimos los recintos
    Habitat sabana = new Habitat("Sabana Africana", "Sabana", 5, 8);
    Habitat zonaPolar = new Habitat("Glaciar", "Polar", 2, 4);

    Leon simba = new Leon("Simba", "Macho", 5, 7);
    Pinguino kowalski = new Pinguino("Kowalski", "Macho", 3, 1);
    Elefante dumbo = new Elefante("Dumbo", "Macho", 10, 2);
    Mono jorge = new Mono("Jorge", "Macho", 2, 3); 

    sabana.AgregarAnimal(simba);
    sabana.AgregarAnimal(dumbo);
    sabana.MostrarInfo();

    Visitante carlos = new Visitante("Carlos", 20, 500.00);
    carlos.MostrarInfo();
    Boleto entrada = new Boleto("TKT-001", carlos);
    entrada.ImprimirTicket(carlos);

    Cuidador juan = new Cuidador("Juan", 35, "EMP-100");
    juan.Alimentar(simba);

    // PRUEBA DE FUEGO: Intentar meter al pingüino en la sabana
    Console.WriteLine("\n=== INICIANDO PRUEBA DE FUEGO ===");
    sabana.AgregarAnimal(kowalski);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"\n[Error de Rango]: {ex.Message}");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"\n[Error]: {ex.Message}");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"\n[Error de Datos]: {ex.Message}");
}