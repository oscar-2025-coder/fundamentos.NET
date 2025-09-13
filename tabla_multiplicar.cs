/* Escribe un programa que pida al usuario un número y muestre su tabla de multiplicar del 1
al 10 */

using System.Numerics;
using System.Reflection;

static class TablaMultiplicar
{
    public static void Ejecutar()
    {
        Console.WriteLine("=== Bienvenido al programa que multiplica cualquier número ===");
        Console.Write("\nPor favor ingrese el número que conocer su tabla de multiplicar: ");

        string? ingresoNumero = Console.ReadLine();

        int numero = int.Parse(ingresoNumero);

        for (int i = 1; i <= 10; i++)
        {
            int resultado = numero * i;
            Console.WriteLine($"{numero} x {i} = {resultado}");
        }
    }
}