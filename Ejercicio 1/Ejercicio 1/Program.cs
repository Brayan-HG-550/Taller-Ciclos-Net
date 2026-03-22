internal class Program
{
    private static void Main(string[] args)
    {
       
          
            int empleadosEntre100y300 = 0;
            int empleadosMasDe300 = 0;
            decimal gastoTotal = default(decimal); 
            int n; 

            Console.WriteLine("Ingrese la cantidad de empleados en la empresa:");
            n = int.Parse(Console.ReadLine()!);

            
            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine($"Ingrese el sueldo del empleado {i}:");
                decimal sueldo = decimal.Parse(Console.ReadLine()!);

                gastoTotal += sueldo;

                if (sueldo >= 100 && sueldo <= 300)
                {
                    empleadosEntre100y300++; 
                }
                else if (sueldo > 300 && sueldo <= 500)
                {
                    empleadosMasDe300++;
                }
            }

            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine($"Empleados que cobran entre $100 y $300: {empleadosEntre100y300}");
            Console.WriteLine($"Empleados que cobran más de $300: {empleadosMasDe300}");
            Console.WriteLine($"El total que gasta la empresa en sueldos es: ${gastoTotal}");
        
    }
}
    
