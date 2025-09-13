/* 12) Escribe un programa que pida al usuario un número y muestre si es positivo, negativo o
cero.*/

static class PedirDatos
{
    public static void Ejecutar()
    {
        Console.WriteLine("Por favor ingrese un número");
        int numeroIngreso = int.Parse(Console.ReadLine() ?? "");

        if (numeroIngreso == 0)
        {
            Console.WriteLine("El numero es igual a 0");

        }
        else if (numeroIngreso > 0)
        {
            Console.WriteLine("El numero es positivo");
        }
        else
        {
            Console.WriteLine("El numero es negativo");
        }
    }
}