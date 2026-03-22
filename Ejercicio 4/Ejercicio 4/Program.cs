internal class Program
{
    private static void Main(string[] args)
    {

            bool continuar = true;


            Console.WriteLine("Contador de dígitos (0 a 999)");
            Console.WriteLine("-----------------------------");

            while (continuar)
            {
                Console.WriteLine("Ingrese un número entre 1 y 999 (Digite 0 para salir):");
                int numero = int.Parse(Console.ReadLine()!);

                if (numero == 0)
                {
                    Console.WriteLine("Se ingresó el valor 0. Finalizando el programa...");
                    continuar = false; 
                }
 
                else if (numero >= 1 && numero <= 9)
                {
                    Console.WriteLine("El número ingresado tiene 1 dígito.");
                }

                else if (numero >= 10 && numero <= 99)
                {
                    Console.WriteLine("El número ingresado tiene 2 dígitos.");
                }

                else if (numero >= 100 && numero <= 999)
                {
                    Console.WriteLine("El número ingresado tiene 3 dígitos.");
                }

                else
                {
                    Console.WriteLine("Error: El número está fuera del rango permitido (0 a 999).");
                }
            }
        
    }
}
