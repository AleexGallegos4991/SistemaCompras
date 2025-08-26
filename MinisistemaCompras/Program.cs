using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinisistemaCompras
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Producto prodcuto = new Producto();
            prodcuto.Administrador();

            Console.ReadKey();
        }
    }
}
