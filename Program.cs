// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
using System;

class Program
{
    static void Main()
    {
        UsuarioService service = new UsuarioService();
        int opcion;

        do
        {
            Console.WriteLine("EXPORTANDO OS DATOS ");
            Console.WriteLine("\n1. Crear\n2. Listar\n3. Actualizar\n4. Eliminar\n0. Salir");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Nombre: ");
                    var nombre = Console.ReadLine();
                    Console.Write("Email: ");
                    var email = Console.ReadLine();
                    service.Crear(nombre, email);
                    break;

                case 2:
                    foreach (var u in service.ObtenerTodos())
                        Console.WriteLine($"{u.Id} - {u.Nombre} - {u.Email}");
                    break;

                case 3:
                    Console.Write("ID: ");
                    int id = int.Parse(Console.ReadLine());
                    Console.Write("Nuevo Nombre: ");
                    nombre = Console.ReadLine();
                    Console.Write("Nuevo Email: ");
                    email = Console.ReadLine();
                    service.Actualizar(id, nombre, email);
                    break;

                case 4:
                    Console.Write("ID: ");
                    id = int.Parse(Console.ReadLine());
                    service.Eliminar(id);
                    break;
            }

        } while (opcion != 0);
    }
}