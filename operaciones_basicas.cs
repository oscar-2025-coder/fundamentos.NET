// 4) Declara dos int, realizar suma, resta, multiplicación y división, y muestra los resultados.

static class Operaciones
{
    public static void Ejecutar()
    {
        int numberOne = 12;
        int numberTwo = 10;

        int suma = numberOne + numberTwo;
        int resta = numberOne - numberTwo;
        int multiplicación = numberOne * numberTwo;
        int division = numberOne / numberTwo;

        Console.WriteLine(suma);
        Console.WriteLine(resta);
        Console.WriteLine(multiplicación);
        Console.WriteLine(division);
    }
}
