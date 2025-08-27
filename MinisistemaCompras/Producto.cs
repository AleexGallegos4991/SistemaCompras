using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MinisistemaCompras
{
    public class Producto
    {
        public int IdProducto { get; private set; }
        public string Nombre { get; set; }
        public double Precio { get; set; }
        public int Stock { get; set; }
        List<Producto> listaProductos = new List<Producto>();
        int contador = 0;
        string path = @"C:\Users\alexg\OneDrive\Documentos\carritoCompras.txt";

        //Cliente
        List<Producto> CarritoCompras = new List<Producto>();

        public Producto() { }
        public Producto(int idProduto, string nombre, double precio, int stock)
        {
            IdProducto = idProduto;
            Nombre = nombre;
            Precio = precio;
            Stock = stock;
        }
        public void MenuPrincipal()
        {
            int opcion = 0;
            while (opcion != 3)
            {
                Console.WriteLine("\nBienvenido a Mini Sistema de compras!");
                Console.WriteLine("Selecciona una opcion:\n" +
                    "1.Administrador\n" +
                    "2.Cliente\n" +
                    "3.SALIR");
                Console.Write("Opcion: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Administrador();
                        break;
                    case 2:
                        Cliente(); 
                        break;
                    case 3:
                        break;
                    default:
                        Console.WriteLine("Error: Seleccione la opcion correcta!");
                        break;
                }
            }
        }
        public void Administrador()
        {
            string usuarioAdmin;
            string contraseñaAdmin;
            int opcion = 0;
            Console.WriteLine("\n----- LOGIN -----");
            Console.Write("Introduce el usuario: ");
            usuarioAdmin = Console.ReadLine();
            Console.Write("Introduce la contraseña: ");
            contraseñaAdmin = Console.ReadLine();
            if (usuarioAdmin == "admin" && contraseñaAdmin == "root")
            {
                while (opcion != 5)
                {
                    Console.WriteLine("\n----- Bienvenido administrado -----");
                    Console.WriteLine("Selecciona la opcion:\n" +
                        "1. Visualizar productos\n" +
                        "2. Agregar Producto\n" +
                        "3. Modificar stock producto\n" +
                        "4. Eliminar producto\n" +
                        "5. Salir\n");
                    Console.Write("Opcion: ");
                    opcion = int.Parse(Console.ReadLine());
                    switch (opcion)
                    {
                        case 1:
                            VisualizarProductos();
                            break;
                        case 2:
                            AgregarProductoAdmin();
                            break;
                        case 3:
                            ModificarStockProductoAdmin();
                            break;
                        case 4:
                            ElimiarProductoAdmin();
                            break;
                        case 5:
                            Console.WriteLine("Saliendo Admin...");
                            MenuPrincipal();
                            break;
                        default:
                            Console.WriteLine("Error: Opcion no existente.");
                            break;
                    }
                }
            }
            else
            {
                Console.WriteLine("Error: Introduce las credenciales correctamente.");
            }
        }
        public void VisualizarProductos()
        {
            Console.WriteLine("\n----- LISTA PRODUCTOS -----");
            foreach (var producto in listaProductos)
            {
                Console.WriteLine($"Id = {producto.IdProducto} - Nombre producto: {producto.Nombre} - Precio: {producto.Precio} - Stock: {producto.Stock}");
            }
        }
        public void AgregarProductoAdmin()
        {
            Console.WriteLine("\n----- AGREGAR PRODUCTO -----");
            Console.Write("Introduce el nombre del producto: ");
            Nombre = Console.ReadLine();
            Console.Write("Introduce el precio del producto: ");
            Precio = double.Parse(Console.ReadLine());
            Console.Write("Introduce el stock del producto: ");
            Stock = int.Parse(Console.ReadLine());
            contador++;
            IdProducto = contador;
            Producto producto = new Producto(IdProducto,Nombre,Precio,Stock);
            listaProductos.Add(producto);
            Console.WriteLine("\nProducto agregado correctamente!");          
        }
        public void ModificarStockProductoAdmin()
        {
            Console.WriteLine("\n----- MODIFICAR PRODUCTO -----");
            Console.Write("Introduce el id del producto a modificar: ");
            int buscarId = int.Parse(Console.ReadLine());
            Producto productoModificar = listaProductos.Find(p=>p.IdProducto==buscarId);
            Console.WriteLine($"El producto a modificar es: Id = {productoModificar.IdProducto} - Nombre producto: {productoModificar.Nombre} - Precio: {productoModificar.Precio} - Stock: {productoModificar.Stock}");
            Console.Write("\nIntroduce el stock del producto: ");
            int nuevoStock = int.Parse(Console.ReadLine());
            productoModificar.Stock = nuevoStock;
            Console.WriteLine("\nStock modificado correctamente!");

        }
        public void ElimiarProductoAdmin()
        {
            Console.WriteLine("\n----- ELIMINAR PRODUCTO -----");
            Console.Write("Introduce el id del producto a eliminar: ");
            int buscarId = int.Parse(Console.ReadLine());
            Producto productoEliminar = listaProductos.Find(p => p.IdProducto == buscarId);
            Console.WriteLine($"El producto a eliminar es: Id = {productoEliminar.IdProducto} - Nombre producto: {productoEliminar.Nombre} - Precio: {productoEliminar.Precio} - Stock: {productoEliminar.Stock}");
            listaProductos.RemoveAll(p => p.IdProducto == buscarId);
            Console.WriteLine("\nProducto eliminado correctamente!");

        }

        public void Cliente()
        {
            int opcionCliente = 0;
            while (opcionCliente != 6)
            {
                Console.WriteLine("\n----- Bienvenido Cliente -----");
                Console.WriteLine("Seleccione la opcion:\n" +
                    "1. Ver stock de productos\n" +
                    "2. Agregar producto al carrito\n" +
                    "3. Quitar producto del carrito\n" +
                    "4. Ver carrito\n" +
                    "5. Pagar productos\n" +
                    "6. SALIR");
                Console.Write("Opcion: ");
                opcionCliente = Convert.ToInt32(Console.ReadLine());
                switch (opcionCliente)
                {
                    case 1:
                        VisualizarProductos();
                        break;
                    case 2:
                        AgregarProductosCarrito();
                        break;
                    case 3:
                        QuitarProductoCarrito();
                        break;
                    case 4:
                        VerCarritoCompras();
                        break;
                    case 5:
                        PagarProductos();
                        break;
                    case 6:
                        Console.WriteLine("Saliendo...");
                        MenuPrincipal();
                        break;
                    default:
                        Console.WriteLine("Error: Seleccione correctamente una opcion");
                        break;
                }
            }
        }
        public void AgregarProductosCarrito()
        {
            Console.WriteLine("\n----- Agregar producto carrito -----");
            Console.Write("Introduce el id del producto: ");
            int idProductoCarrito = int.Parse(Console.ReadLine());
            Producto seleccionarProducto = listaProductos.Find(p=>p.IdProducto==idProductoCarrito);
            CarritoCompras.Add(seleccionarProducto);
            Console.WriteLine("\nProducto agregado correctamente!");

        }
        public void QuitarProductoCarrito()
        {
            Console.WriteLine("\n----- Quitar producto carrito -----");
            Console.Write("Introduce el id del producto: ");
            int idProductoCarrito = int.Parse(Console.ReadLine());
            CarritoCompras.RemoveAll(p=>p.IdProducto == idProductoCarrito);
            Console.WriteLine("\nProducto eliminado correctamente!");
        }
        public void VerCarritoCompras()
        {
            foreach (var producto in CarritoCompras)
            {
                Console.WriteLine($"Producto: {producto.Nombre} - Precio: {producto.Precio}");
            }
        }
        public void PagarProductos()
        {
            using(StreamWriter sw = new StreamWriter(path))
            {
                foreach(Producto producto in CarritoCompras)
                {
                    sw.WriteLine($"Producto: {producto.Nombre} - Precio: {producto.Precio}");
                }
                var totalPrecio = from carrito in CarritoCompras
                                          select carrito.Precio;
                double totalPagar = totalPrecio.Sum();
                string pagar = $"\nEl total a pagar es: ${totalPagar}";
                sw.WriteLine(pagar);
            }
        }
    }
}
