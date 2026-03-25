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

       // Ejercicio 9
Console.Clear();
MostrarTitulo(9, "DIFERENCIA DE FRACCIONES");

for(int i = 1; i <= 3; i++) {
    Console.WriteLine($"Prueba {i}:");

    Console.Write("por favor ingrese la primera fracción (ejemplo 1/2): ");
    string[] p1 = Console.ReadLine()!.Split('/');
    int num1 = int.Parse(p1[0]);
    int den1 = int.Parse(p1[1]);
    Console.Write("Por favor ingrese la segunda fracción (ejemplo 1/3): ");
    string[] p2 = Console.ReadLine()!.Split('/');
    int num2 = int.Parse(p2[0]);
    int den2 = int.Parse(p2[1]);

    int numRes = Math.Abs((num1 * den2) - (num2 * den1));
    int denRes = den1 * den2;

    if (numRes == 0) {
        Console.WriteLine("Su resultado es: 0\n");
    } else {
        Console.WriteLine($"Su resultado es: {numRes}/{denRes}\n");
    }

}
EsperarSiguiente();

        // Ejercicio 10
        MostrarTitulo(10, "STRING LENGTH");
        for(int i = 1; i <= 3; i++) {
            Console.Write($"Prueba {i} - Por favor ingrese una palabra: ");
            string p = Console.ReadLine();
            Console.WriteLine($"Su esultado es: {p.Length}");
        }
        EsperarSiguiente();

        // Ejercicio11
        MostrarTitulo(11, "AVERAGE OF FOUR");
        for(int i = 1; i <= 3; i++) {
            Console.WriteLine($"Prueba {i}:");
            double total = 0;
            for(int j = 1; j <= 4; j++) {
                Console.Write($"Número {j}: ");
                total += double.Parse(Console.ReadLine());
            }
            Console.WriteLine($"Su resultado es el (promedio): {total/4}");
        }
        EsperarSiguiente();

        // Ejercicio 12
        MostrarTitulo(12, "SMALLEST OF FIVE");
        for(int i = 1; i <= 3; i++) {
            Console.WriteLine($"Prueba {i}:");
            int menor = int.MaxValue;
            for(int j = 1; j <= 5; j++) {
                Console.Write($"Número {j}: ");
                int actual = int.Parse(Console.ReadLine());
                if(actual < menor) menor = actual;
            }
            Console.WriteLine($"Su resultado (menor): {menor}");
        }
        EsperarSiguiente();

        // Ejercicio 13
        MostrarTitulo(13, "VOWEL COUNTER");
        for(int i = 1; i <= 3; i++) {
            Console.Write($"Prueba {i} - Por favor ingrese una  palabra: ");
            string pal = Console.ReadLine().ToLower();
            int v = 0;
            foreach(char c in pal) if("aeiouáéíóú".Contains(c)) v++;
            Console.WriteLine($"Su resultado de (vocales): {v}");
        }
        EsperarSiguiente();

        // Ejercicio 14
        MostrarTitulo(14, "FACTORIAL FINDER");
        for(int i = 1; i <= 3; i++) {
            Console.Write($"Prueba {i} - Por favor ingrese un número: ");
            int n = int.Parse(Console.ReadLine());
            long fact = 1;
            for(int k = 1; k <= n; k++) fact *= k;
            Console.WriteLine($"Su resultado es: {fact}");
        }
        EsperarSiguiente();

        // Ejercicio 15
        MostrarTitulo(15, "INRANGE VALIDATOR");
        for(int i = 1; i <= 3; i++) {
            Console.Write($"Prueba {i} - Ingrese un número del (10-20): ");
            int num = int.Parse(Console.ReadLine());
            if (num >= 10 && num <= 20) Console.WriteLine("Su resultado: Está en el rango.");
            else Console.WriteLine("SU resultado: Esta fuera del rango.");
        }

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