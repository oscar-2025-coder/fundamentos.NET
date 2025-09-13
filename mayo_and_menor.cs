//8) Declara un int y escribe un programa que indique si es mayor, menor o igual a 10

static class Comparar
{
    public static void Ejecutar()
    {
        int numero = 10;

        if (numero > 10)
        {
            Console.WriteLine("El numero es mayor que 10");

        }
        else if (numero < 10)
        {
            Console.WriteLine("El numero es menor que 10");
        }
        else
        {
            Console.WriteLine("El numero es igual a 10");
        }
    }
}