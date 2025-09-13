/* Declara dos int, realiza comparaciones de igualdad, desigualdad, mayor que y menor que,
y muestra los resultados.*/

static class Comparaciones
{
    public static void Ejecutar()
    {
        // declaración de los numeros 

        int number_one = 20;
        int number_two = 40;

        Console.WriteLine(number_one == number_two); // comparando igualdad 
        Console.WriteLine(number_one != number_two); // desigualdad 
        Console.WriteLine(number_one > number_two); // mayor que 
        Console.WriteLine(number_one < number_two); // menor que 

    }
}