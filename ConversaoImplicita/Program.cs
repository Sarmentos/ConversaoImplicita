using System;

namespace ConversaoImplicita
{
    class Program
    {
        static void Main(string[] args)
        {
            float x = 4.5f;

            double y = x; // Conversão implícita de float para double

            Console.WriteLine(y);

            double a;
            int b;

            a = 5.1;
            b = (int)a; // Casting explícito de double para int

            Console.WriteLine(b);

            int c = 5;
            int d = 2;

            double resultado = (double) c / d;

            Console.WriteLine(resultado);
        }
    }
}
