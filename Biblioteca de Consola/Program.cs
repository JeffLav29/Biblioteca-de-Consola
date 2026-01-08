using System.Linq;
using Biblioteca_de_Consola;

class Program
{
    static void Main(string[] args)
    {
        bool continuar = true;

        while (continuar)
        {
            Console.Clear();
            Console.WriteLine("\n--- GESTIÓN DE BIBLIOTECA ---");
            Console.WriteLine("1. Ver todo el inventario");
            Console.WriteLine("2. Buscar un libro por nombre");
            Console.WriteLine("3. Ver reporte de antigüedad");
            Console.WriteLine("4. Prestar");
            Console.WriteLine("5. Devolver");
            Console.WriteLine("6. Salir");
            Console.Write("Selecciona una opción: ");

            string opcion = Console.ReadLine()?.Trim() ?? "";

            Console.Clear();

            try
            {
                switch(opcion)
                {
                    case "1":
                        Console.WriteLine("--- INVENTARIO (Desde SQL Server) ---");

                        using (var db = new BibliotecaContext())
                        {
                            var librosEnBaseDatos = db.Libros.ToList();

                            if (!librosEnBaseDatos.Any())
                            {
                                Console.WriteLine("La biblioteca esta vacia en la base de datos");
                            }
                            else
                            {
                                foreach (var item in librosEnBaseDatos)
                                {
                                    item.MostrarInformacion();
                                }
                            }
                        }
                        Console.WriteLine("\nPresione Enter para continuar");
                        Console.ReadKey();
                        break;
                    case "2":
                        Console.WriteLine("\n--- BUSCADOR ---\n");

                        Console.WriteLine("Ingrese el nombre del ejemplar: ");
                        string nombreEjemplar = Console.ReadLine()?.Trim() ?? "";

                        using (var db = new BibliotecaContext())
                        {
                            var publicacionesEncontradas = db.Libros
                                .Where(b=> b.Titulo.StartsWith(nombreEjemplar)).ToList();

                            if (publicacionesEncontradas.Any())
                            {
                                Console.WriteLine("\n¡Ejemplar encontrado en la Base de Datos!\n");

                                foreach (var item in publicacionesEncontradas)
                                {
                                    item.MostrarInformacion();
                                }
                            }
                            else
                            {
                                Console.WriteLine("Ejemplar no encontrado en SQL.");
                            }
                        }

                        Console.WriteLine("\n(Presiona Enter para continuar)");
                        Console.ReadKey();
                        break;
                    case "3":
                        using(var db = new BibliotecaContext())
                        {
                            var reporteAntiguedad = db.Libros
                                .Select(b => new
                                {
                                    Nombre = b.Titulo,
                                    Antiguedad = 2026 - b.AnioPublicacion
                                }).ToList();

                            Console.WriteLine("REPORTE DE ANTIGUEDAD DE LIBROS");
                            Console.WriteLine(new string('-', 50));

                            foreach (var item in reporteAntiguedad)
                            {
                                Console.WriteLine($"{item.Nombre, -40} | {item.Antiguedad, 4} años");
                            }
                        }
                        Console.WriteLine("\n(Presiona Enter para continuar)");
                        Console.ReadKey();
                        break;
                    case "4":
                        Console.WriteLine("--- PRESTAMOS ---");

                        Console.WriteLine("Digite el nombre del libro: ");
                        string nombrePrestar = Console.ReadLine()?.Trim() ?? "";

                        using(var db = new BibliotecaContext())
                        {
                            var coincidenciasPrestamos = db.Libros
                                .Where(b => b.Titulo.StartsWith(nombrePrestar)).ToList();

                            if (coincidenciasPrestamos.Any())
                            {
                                Console.WriteLine("\nSe encontraron varios libros: ");

                                for (int i = 0; i < coincidenciasPrestamos.Count; i++)
                                {
                                    Console.WriteLine($"{i + 1}. {coincidenciasPrestamos[i].Titulo}");
                                }

                                Console.WriteLine("Digitar la eleccion de libro: ");
                                if (!int.TryParse(Console.ReadLine()?.Trim(), out int eleccion) || eleccion < 1 || eleccion > coincidenciasPrestamos.Count)
                                {
                                    Console.WriteLine("Opcion invalida!");
                                    Console.ReadKey();
                                    break;
                                }

                                var seleccionado = coincidenciasPrestamos[eleccion-1];

                                seleccionado.Prestar();

                                db.SaveChanges();
                            }
                            else
                            {
                                Console.WriteLine("No se encontraron libros con ese nombre");
                            }
                        }
                        Console.WriteLine("\n(Presiona Enter para continuar)");
                        Console.ReadKey();
                        break;
                    case "5":
                        Console.WriteLine("--- DEVOLUCIONES ---");

                        Console.WriteLine("\nIngrese el nombre del libro que quiere devolver: ");
                        string nombreDevolucion = Console.ReadLine()?.Trim() ?? "";

                        using (var db = new BibliotecaContext())
                        {
                            var coincidencias = db.Libros
                                .Where(b => b.Titulo.StartsWith(nombreDevolucion)).ToList();

                            if (coincidencias.Any())
                            {
                                Console.WriteLine("\nElige cual libro desea devolver: ");
                                for (int i = 0; i < coincidencias.Count; i++)
                                {
                                    Console.WriteLine($"{i+1} . {coincidencias[i].Titulo}");
                                }

                                Console.Write("\nDigite su opcion: ");
                                if (!int.TryParse(Console.ReadLine()?.Trim(), out int eleccion) || eleccion<1 || eleccion > coincidencias.Count)
                                {
                                    Console.WriteLine("Opcion invalida!");
                                    Console.ReadKey();
                                    break;
                                }

                                var seleccionado = coincidencias[eleccion-1];

                                seleccionado.Devolver();
                                db.SaveChanges();
                            }
                        }
                        Console.WriteLine("\n(Presiona Enter para continuar)");
                        Console.ReadKey();
                        break;
                    case "6":
                        Console.WriteLine("¡Hasta luego!");
                        continuar = false;
                        break;
                    default:
                        Console.WriteLine("Opciones no validad.");
                        break;
                }
            }catch (Exception ex)
            {
                Console.WriteLine("\n🔴 ¡Ups! Ocurrió un error inesperado.");
                Console.WriteLine($"Detalle técnico: {ex.Message}");
                Console.WriteLine("Presiona Enter para reiniciar el menú...");
                Console.ReadKey();
            }
        }

    }

}