// Extrae una subcadena de un string y muestra la subcadena y su longitud


static class ExtraerSubcadena
{
    public static void Ejecutar()
    {
        Console.Write("Ingrese un mensaje: ");
        string texto = Console.ReadLine() ?? "";

        Console.Write("Ingresa un indice: ");
        string indice = Console.ReadLine() ?? "";

        Console.Write("Ingresa una longitud: ");
        string longitud = Console.ReadLine() ?? "";

        int starIndex = int.Parse(indice);
        int end = int.Parse(longitud);

        string subcadena = texto.Substring(starIndex, end);

        Console.WriteLine($"subcadena: {subcadena}");
        Console.WriteLine($"Longitud: {subcadena.Length}");
    

    }
}