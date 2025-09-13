// 3) Convierte un string a mayúsculas y a minúsculas.
static class Convierte
{
    public static void Ejecutar()
    {
        Console.WriteLine("Escribe un mensaje:");

        string? Message = Console.ReadLine();

        if (Message != null)
        {
            Console.WriteLine(Message.ToLower());

            Console.WriteLine(Message.ToUpper());
        }
    }
        
}
