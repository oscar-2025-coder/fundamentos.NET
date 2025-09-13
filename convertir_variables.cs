// 11) Declara una variable int, conviértela a double y muestra ambos valores.

static class ConvertirVariable
{
    public static void Ejecutar()
    {
        double numero  = 48.75;

        int valor = (int)numero;

        Console.WriteLine($"Numero double  sin convertir { numero}");
        Console.WriteLine($"Numero convertido a entero {valor}");

    }
}