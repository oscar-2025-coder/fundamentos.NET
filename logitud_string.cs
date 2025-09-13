// Concatena dos strings y muestra la longitud de cada uno

static class ConcatenarLongitud
{
    public static void Ejecutar()
    {
        // pedir el ingreso del usuario
        Console.Write("Ingresa nombre completo: ");
        string nombres = Console.ReadLine() ?? "";

        Console.Write("Ingrese apellidos completos: ");
        string apellidos = Console.ReadLine() ?? "";

        string NombreCompleto = nombres + "" + apellidos;

        Console.WriteLine($"\nLongitud del nombre {nombres.Length}");
        Console.WriteLine($"\nLongitud de los apellidos {apellidos.Length}");
        Console.WriteLine($"\nNombre completo: {NombreCompleto}");
        Console.WriteLine($"\nLongitud del nombre completo {nombres.Length}");
        
    }
}