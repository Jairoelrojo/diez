// Cree un diccionario de inventario. Permita al usuario eliminar un producto ingresando su código.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<int, string> inventario = new Dictionary<int, string>();
        
            inventario.Add(1, "Manzanas");
            inventario.Add(2, "Naranjas" );
            inventario.Add(3, "Plátanos" );
            inventario.Add(4, "Peras" );
            inventario.Add(5, "Uvas" );

        Console.WriteLine("Inventario actual: ");
        foreach (var item in inventario)
        {
            Console.WriteLine($"{item.Key}: {item.Value}");
        }
        
        Console.WriteLine("Ingrese el código del producto que desea eliminar:");
        int codigo = int.Parse(Console.ReadLine());
        
        if (inventario.Remove(codigo))   // Eliminar el producto del inventario
        {
            Console.WriteLine(" El Producto con código: " + codigo ," ha sido eliminado.");
        }
        else
        {
            Console.WriteLine("No se encontró un producto con el código: " + codigo);
        }
        
        Console.WriteLine("\nInventario actualizado:");   // Mostrar inventario actualizado
        foreach (var item in inventario)
        {
            Console.WriteLine($"{item.Key}: {item.Value}");
        }
    }
}
