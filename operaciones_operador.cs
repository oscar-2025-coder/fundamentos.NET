// Declara dos variables double, realiza suma, resta, multiplicación y división, y muestra los resultados.

static class OperacionesDouble
{
    public static void Ejecutar()
    {
        double numeroUno = 10;
        double numeroDos = 6;

        double suma = numeroUno + numeroDos;
        double resta = numeroUno - numeroDos;
        double multiplicacion = numeroUno * numeroDos;
        double division = numeroUno / numeroDos;

        Console.WriteLine($"El resultado de la suma es {suma}");
        Console.WriteLine($"El resultado de la resta es {resta}");
        Console.WriteLine($"El resultado de la multiplicación es {multiplicacion}");
        Console.WriteLine($"El resultado de la división es {division:F2}");

    }
}

