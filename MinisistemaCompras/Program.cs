using System;

namespace MinisistemaCompras
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool ciclo = true;
            while (ciclo)
            {
                try
                {
                    Producto prodcuto = new Producto();
                    prodcuto.MenuPrincipal();
                    ciclo = false;
                    Console.WriteLine("Saliendo Sistema...");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"ERROR: {e}");
                }
            }
            Console.ReadKey();
        }
    }
}
