internal class Program
{
    private static void Main(string[] args)
    {

       
            Console.WriteLine("Tabla de multiplicar del 5:");
            Console.WriteLine("---------------------------");

            for (int i = 1; i <= 10; i++)
            {
      
                int resultado = 5 * i;

                Console.WriteLine($"5 x {i} = {resultado}");
            }

            Console.WriteLine("---------------------------");
            Console.WriteLine("Fin de la tabla.");
       
    }
}
       
    