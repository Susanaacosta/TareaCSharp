using System;

class Program 
{
    static void Main() 
    {
        // Ejercicio 1
        MostrarTitulo(1, "POTENCIA POSITIVA");
        for(int i = 1; i <= 3; i++) {
            Console.Write($"Prueba {i} - Por favor ingrese un número: ");
            double n1 = double.Parse(Console.ReadLine()!);
            if (n1 > 0) Console.WriteLine($"Su resultado es: {n1 * n1}");
            else if (n1 < 0) Console.WriteLine("Su resultado es un: Número negativo.");
            else Console.WriteLine("Su resultado es: 0");
        }
        EsperarSiguiente();

        // Ejercicio 2
        MostrarTitulo(2, "DOUBLE OR TRIPLE");
        for(int i = 1; i <= 3; i++) {
            Console.WriteLine($"Prueba {i}:");
            Console.Write("Por favor ingrese su primer número: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Por favor ingrese su segundo número: ");
            int b = int.Parse(Console.ReadLine());
            if (a >= b) Console.WriteLine($"Su resultado es: {a * 2}");
            else Console.WriteLine($"Su resultado es: {b * 3}");
        }
        EsperarSiguiente();

        // Ejercicio 3
        MostrarTitulo(3, "ROOT OR SQUARE");
        for(int i = 1; i <= 3; i++) {
            Console.Write($"Prueba {i} - Ingrese un número: ");
            double n3 = double.Parse(Console.ReadLine());
            if (n3 > 0) Console.WriteLine($"Resultado: {Math.Sqrt(n3):F2}");
            else Console.WriteLine($"Resultado: {n3 * n3}");
        }
        EsperarSiguiente();

        // Ejercicio 4
        MostrarTitulo(4, "PERÍMETRO DE CÍRCULO");
        for(int i = 1; i <= 3; i++) {
            Console.Write($"Prueba {i} - Por favor ingrese el radio de un circulo: ");
            double r = double.Parse(Console.ReadLine());
            Console.WriteLine($"Su resultado es: {2 * Math.PI * r:F2}");
        }
        EsperarSiguiente();

        // EjercicioO 5
        MostrarTitulo(5, "DÍA LABORAL (1-7)");
        for(int i = 1; i <= 3; i++) {
            Console.Write($"Prueba {i} - Por favor ingrese un número del día de la semana correspondiente: ");
            int d = int.Parse(Console.ReadLine());
            string[] dias = {"Lunes", "Martes", "Miércoles", "Jueves", "Viernes"};
            if (d >= 1 && d <= 5) Console.WriteLine($"Su resultado es: {dias[d-1]}");
            else Console.WriteLine("Su resultado es: Este número se encuentra fuera del rango laboral.");
        }
        EsperarSiguiente();

        // Ejercicio 6
        MostrarTitulo(6, "TAX CALCULATOR");
        for(int i = 1; i <= 3; i++) {
            Console.Write($"Prueba {i} - Por favor ingrese su salario anual: ");
            double s = double.Parse(Console.ReadLine());
            if (s > 12000) Console.WriteLine($"Impuesto a pagar es: {(s - 12000) * 0.15}");
            else Console.WriteLine("Su esultado es: Usted no debe impuestos.");
        }
        EsperarSiguiente();

        // Ejercicio 7
        MostrarTitulo(7, "REMAINDER FINDER");
        for(int i = 1; i <= 3; i++) {
            Console.Write($"Prueba {i} - Dividendo: ");
            int d1 = int.Parse(Console.ReadLine());
            Console.Write("Divisor: ");
            int d2 = int.Parse(Console.ReadLine());
            Console.WriteLine($"Su resultado es un (residuo): {d1 % d2}");
        }
        EsperarSiguiente();

        // Ejercicio 8
        MostrarTitulo(8, "LA SUMA DE LOS NUMEROS PARES ENTRE (1-50)");
        int suma = 0;
        for (int i = 2; i <= 50; i += 2) suma += i;
        Console.WriteLine($"La suma automática es: {suma}");
        EsperarSiguiente();

      
        Console.WriteLine("\n--- FIN DE LA ACIVIDAD ---");
    }

    static void MostrarTitulo(int n, string t) {
        Console.WriteLine("\n========================================");
        Console.WriteLine($" EJERCICIO {n}: {t}");
        Console.WriteLine("========================================");
    }

    static void EsperarSiguiente() {
        Console.WriteLine("\nPresione enter para ir al siguiente ejercicio...");
        Console.ReadKey();
        Console.Clear();
    }
}