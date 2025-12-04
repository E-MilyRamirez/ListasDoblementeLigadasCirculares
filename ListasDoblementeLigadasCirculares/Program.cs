using System;

//Lista de personajes, en este caso, sobre los Maverick Hunters de  Megaman X
namespace ListasDoblementeLigadasCirculares
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Lista lista = new Lista();

            //Maverick Hunters predeterminados en la lista
            lista.Agregar("Zero");
            lista.Agregar("X");
            lista.Agregar("Axl");

            int opcion = 0;

            do
            {
                Console.WriteLine("Lista de Maverick Hunters :D");
                Console.WriteLine("Elige una opción: ");
                Console.WriteLine("1. Agregar");
                Console.WriteLine("2. Mostrar");
                Console.WriteLine("3. Buscar");
                Console.WriteLine("4. Eliminar");
                Console.WriteLine("5. Salir");
                Console.WriteLine("6. Opción extra: Mostrar en reversa");


                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Intenta de nuevo");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingresa un nombre a agregar: ");
                        string valor = Console.ReadLine()!;
                        lista.Agregar(valor);
                        Console.WriteLine($"'{valor}' agregado con éxito");
                        break;

                    case 2:
                        Console.WriteLine("Nombres en la lista");
                        Console.WriteLine(lista.ObtenerDatos());
                        break;

                    case 3:
                        Console.Write("Nombre a buscar: ");
                        string busqueda = Console.ReadLine()!;
                        var encontrado = lista.Buscar(busqueda);

                        if (encontrado != null)
                            Console.WriteLine($"'{busqueda}' está en la lista");
                        else
                            Console.WriteLine($"'{busqueda}' No existe... Aún :>");
                        break;

                    case 4:
                        Console.Write("Nombre a eliminar: ");
                        string eliminado = Console.ReadLine()!;
                        bool resultado = lista.Eliminar(eliminado);

                        if (resultado)
                            Console.WriteLine($"'{eliminado}' eliminado");
                        else
                            Console.WriteLine($"'{eliminado}' no existe todavía");
                        break;

                    case 5:
                        Console.WriteLine("Saliendo...");
                        break;

                    case 6:
                        Console.Clear();
                        Console.WriteLine("Lista en reversa: ");
                        Console.WriteLine(lista.ObtenerDatosReversa());
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

            } while (opcion != 5);
        }
    }
}