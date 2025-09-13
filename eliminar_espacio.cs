/* Elimina los espacios en blanco al inicio y al final de un string, y formatea el string para que
empiece con mayúscula y el resto en minúsculas.*/

static class ElinimarEspacios
{
    public static void Ejecutar()
    {
        // asignar texto a una variable 
        string texto = "oscar leonardo";

        string limpio = texto.Trim();

        char primera = char.ToUpper(limpio[0]);

        string resto = limpio.Substring(1).ToLower();

        string resultado = primera + resto;

        Console.WriteLine(resultado); 


    }
}