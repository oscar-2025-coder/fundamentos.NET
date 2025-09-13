// 6) Busca una palabra específica en un string y reemplazarla por otra

static class Buscar
{
    public static void Ejecutar()
    {
        string Texto = "C# es el peor lenguaje de programación del mundo";


        string new_word = Texto.Replace("peor", "mejor");

        Console.WriteLine(new_word);


    }
}