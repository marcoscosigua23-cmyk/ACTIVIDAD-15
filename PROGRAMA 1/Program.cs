using System;
using System.Timers;

Dictionary<int, producto> productos = new Dictionary<int, producto>();
int opcion; 
bool entrar = false;    
do
{
    Console.WriteLine("1. Agregar producto");
    Console.WriteLine("2. Modificar producto");
    Console.WriteLine("3. Eliminar producto");
    Console.WriteLine("4. Buscar producto");
    Console.WriteLine("5. Mostrar todos los productos");
    Console.WriteLine("6. Registrar venta"  );
    Console.WriteLine("7. Registrar compra o ingreso de inventario");
    Console.WriteLine("8. Mostrar productos mas caro");
    Console.WriteLine("9. Mostrar producto con menor existencia");
    Console.WriteLine("10. Mostrar el valor total del inventario");
    Console.WriteLine("11. Salir");

    opcion=int .Parse(Console.ReadLine());
    switch (opcion)
    {
        case 1:

            Console.WriteLine("Ingrese el codigo del producto");
            int codigo=int.Parse(Console.ReadLine());  
            Console.WriteLine("Ingrese el nombre del producto"  );
            string nombre=Console.ReadLine();
            Console.WriteLine("Ingrese el precio del producto");
            double precio=double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese la cantidad en existencia del producto");
            int cantidadenexistencia=int.Parse(Console.ReadLine());
            productos.Add(codigo, new producto { codigo = codigo, nombre = nombre, precio = precio, cantidadenexistencia = cantidadenexistencia });
            
             entrar = true;
            Console.ReadKey();
            break;
            case 2:
            if (entrar == false)
            {
                Console.WriteLine("No hay productos registrados");
                Console.ReadKey();
                break;
            }
            Console.WriteLine("Ingrese el codigo a modificar");
            codigo =int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el nuevo nombre del producto");
            nombre=Console.ReadLine();
            Console.WriteLine("Ingrese el nuevo precio del producto");
            precio=double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese la nueva cantidad en existencia del producto");
            cantidadenexistencia=int.Parse(Console.ReadLine());
            productos[codigo] = new producto { codigo = codigo, nombre = nombre, precio = precio, cantidadenexistencia = cantidadenexistencia };
           
            Console.ReadKey();
            break;
            case 3:
            if (entrar == false)
            {
                Console.WriteLine("No hay productos registrados");
                Console.ReadKey();
                break;
            }
            Console.WriteLine("Ingrese el codigo a eliminar");
            codigo=int.Parse(Console.ReadLine());
            productos.Remove(codigo);
            break;
            case 4: 
            if (entrar == false)
            {
                Console.WriteLine("No hay productos registrados");
                Console.ReadKey();
                break;
            }
            Console.WriteLine("Ingrese el codigo a buscar");
            codigo=int.Parse(Console.ReadLine());
            foreach (var item in productos)
            {
                if (item.Key == codigo)
                {
                    item.Value.mostrar();
                }
            }

            Console.ReadKey();
            break;
            case 5:
            if (entrar == false)
            {
                Console.WriteLine("No hay productos registrados");
                Console.ReadKey();
                break;
            }
            Console.WriteLine("Lista de productos");
            foreach (var item in productos)
                {
                item.Value.mostrar();
               }
            Console.ReadKey();
            break;
            case 6:
            Console.WriteLine("Ingrese el codigo del producto");
            codigo=int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese la cantidad a vender");
            cantidadenexistencia=int.Parse(Console.ReadLine());
            foreach (var item in productos) 
                {
                if (item.Key == codigo)
                {
                    if (item.Value.cantidadenexistencia >= cantidadenexistencia)
                    {
                        item.Value.cantidadenexistencia -= cantidadenexistencia;
                        Console.WriteLine("Venta registrada");
                    }
                    else
                    {
                        Console.WriteLine("No hay suficiente cantidad en existencia");
                    }
                }
            }
            Console.ReadKey();
            break;
            case 7:
            Console.WriteLine("Ingrese el codigo del producto");
            codigo=int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese la cantidad a ingresar");
            cantidadenexistencia=int.Parse(Console.ReadLine());
            foreach (var item in productos) 
                {
                if (item.Key == codigo)
                {
                    item.Value.cantidadenexistencia += cantidadenexistencia;
                    Console.WriteLine("Ingreso registrado");
                }
            }
            Console.ReadKey();
            break;
            case 8:
            Console.WriteLine("Producto mas costoso");
                double maxprecio = double.MinValue;
            foreach (var item in productos)
                {
                if (item.Value.precio > maxprecio)
                {
                    maxprecio = item.Value.precio;
                   
                }
            }



            
            Console.ReadKey();
            break;


    }
    Console.Clear();
} while (opcion != 11);



class producto
{
    public int codigo;
    public string nombre;
    public double precio;
    public int cantidadenexistencia;
   
    public void mostrar()
    {
        Console.WriteLine($"CÓDIGO: {codigo}|NOMBRE: {nombre}|PRECIO: {precio}|CANTIDAD EN EXISTENCIA: {cantidadenexistencia} ");
    }

}