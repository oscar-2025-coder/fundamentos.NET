// 7) Pide al usuario su nombre y edad, luego imprime un mensaje con esta información.

static class IngresoDatos
{
    public static void Ejecutar()
    {
        // Ingreso del nombre del usuario 

        Console.WriteLine("Por favor ingresa tu nombre.");
        string? name = Console.ReadLine();

        Console.WriteLine("Por favor ingresa tu edad.");
        int edad = Convert.ToInt32(Console.ReadLine());

    
        Console.WriteLine($"Hola tu nombre es {name} y tienes {edad} años");
        
        
    }
}