internal class Program
{
    private static void Main(string[] args)
    {
   

            Random aleatorio = new Random();
            int suma = 0;
            int segundoNumero = 0;
            int antepenultimoNumero = 0;

            Console.WriteLine("Generando los 15 números aleatorios...\n");

            for (int i = 1; i <= 15; i++)
            {

                int numeroAleatorio = aleatorio.Next(5, 16);
                suma += numeroAleatorio;

                if (numeroAleatorio % 2 != 0)
                {
                    Console.WriteLine($"eres impar: {numeroAleatorio}");
                }

                if (i == 2)
                {
                    segundoNumero = numeroAleatorio;
                }

                if (i == 13)
                {
                    antepenultimoNumero = numeroAleatorio;
                }
            }

            decimal promedio = (decimal)suma / 15;

         
            Console.WriteLine("\n-------------------------------------------------");
            Console.WriteLine($"El segundo número generado fue: {segundoNumero}");
            Console.WriteLine($"El antepenúltimo número generado fue: {antepenultimoNumero}");
            Console.WriteLine($"La multiplicación de ambos es: {segundoNumero * antepenultimoNumero}");
            Console.WriteLine($"La suma de todos los números es: {suma}");
            Console.WriteLine($"El promedio de los números es: {promedio}");
        
    }
}
    
