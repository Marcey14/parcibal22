using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Habitacion
    {
        public string codigo;
        public string tipo;
        public double precio;
        public int cantidad;
        public string estado;


        static void Main(string[] args)
        {
            Dictionary<string, Habitacion> habitaciones = new Dictionary<string, Habitacion>();
            int opcion;
            do
            {
                Console.WriteLine("---BIENVENIDO---");
                Console.WriteLine("1. Agregar Habitacion");
                Console.WriteLine("2. Modificar Habitacion");
                Console.WriteLine("3. Eliminar Habitacion");
                Console.WriteLine("4. Buscar Habitacion");
                Console.WriteLine("5. Mostrar Habitaciones");
                Console.WriteLine("6. Registrar Reserva");
                Console.WriteLine("7. Registar Salida de Huesped");
                Console.WriteLine("8. Mostrar Habitacion mas cara");
                Console.WriteLine("9. Mostrar la habitación con menor cantidad de noches reservadas");
                Console.WriteLine("10. Mostrar el valor total estimado de reservaciones");
                Console.WriteLine("11. Salir");

                while (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("---ERROR---");
                }

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("");
                        Console.WriteLine("1. Agregar Habitacion");
                        Console.WriteLine("");
                        Console.WriteLine("Ingrese el codigo de Habitacion");
                        string codigo = Console.ReadLine();

                        if (habitaciones.ContainsKey(codigo))
                        {
                            Console.WriteLine("Ya Existe");
                            break;
                        }
                        Habitacion h = new Habitacion();
                        h.codigo = Console.ReadLine();

                        do
                        {
                            Console.WriteLine("Precio por Noche");
                        } while (!double.TryParse(Console.ReadLine(), out h.precio) || h.precio < 0);

                        do
                        {
                            Console.WriteLine("Noches reservadas");
                        } while (!int.TryParse(Console.ReadLine(), out h.cantidad) || h.cantidad < 0);

                        Console.WriteLine("Estado (Disponible/Reserva)");
                        h.estado = Console.ReadLine();

                        habitaciones.Add(codigo, h);
                        Console.WriteLine("Habitacion Agregada");
                        break;
                    case 2:
                        Console.WriteLine("");
                        Console.WriteLine("2. Modificar Habitacion");
                        Console.WriteLine("");

                        Console.WriteLine("Codigo a Modificar");
                        codigo = Console.ReadLine();

                        if (habitaciones.ContainsKey(codigo))
                        {
                            Habitacion mod = habitaciones[codigo];

                            Console.WriteLine("Nuevo ");
                            mod.tipo = Console.ReadLine();

                            do
                            {
                                Console.WriteLine("Nuevo Precio");
                            } while (!double.TryParse(Console.ReadLine(), out mod.precio) || mod.precio < 0);

                            do
                            {
                                Console.WriteLine("Nueva Noche");
                            } while ((!int.TryParse(Console.ReadLine(), out mod.cantidad) || mod.cantidad < 0));

                            Console.WriteLine("Nuevo estado");
                            mod.estado = Console.ReadLine();

                            Console.WriteLine("Modificaciones Hechas");
                        }
                        else
                        {
                            Console.WriteLine("No Existe Habiatacion");
                        }
                        break;
                    case 3:
                        Console.WriteLine("");
                        Console.WriteLine("3. Eliminar Habitacion");
                        Console.WriteLine("");

                        Console.WriteLine("Codigo a Eliminar");
                        codigo = Console.ReadLine();

                        if (habitaciones.Remove(codigo))
                            Console.WriteLine("Eliminado");
                        else
                            Console.WriteLine("No Existe Habitacion");
                        break;
                    case 4:
                        Console.WriteLine("");
                        Console.WriteLine("4. Buscar Habitacion");
                        Console.WriteLine("");

                        Console.WriteLine("Codigo a Buscar");
                        codigo = Console.ReadLine();

                        if (habitaciones.ContainsKey(codigo))
                        {
                            Habitacion b = habitaciones[codigo];
                            Console.WriteLine($"Codigo {b.codigo}, tipo {b.tipo}, Precio {b.precio}, Noches {b.cantidad}, estado {b.estado}");
                        }
                        break;
                    case 5:
                        Console.WriteLine("");
                        Console.WriteLine("5. Mostrar Habitaciones");
                        Console.WriteLine("");

                        foreach (var item in habitaciones)
                        {
                            Habitacion x = item.Value;
                            Console.WriteLine($"Código: {x.codigo}, Tipo: {x.tipo}, Precio: {x.precio}, Noche:{x.cantidad}, Estado: {x.estado} ");
                        }
                        break;
                    case 6:
                        Console.WriteLine("");
                        Console.WriteLine("6. Registrar Reserva");
                        Console.WriteLine("");
                        Console.WriteLine("Ingrese el Codigo");
                        codigo = Console.ReadLine();

                        if (habitaciones.ContainsKey(codigo))
                        {
                            Habitacion r = habitaciones[codigo];
                            
                        }

                        break;
                    case 7:
                        Console.WriteLine("7. Registar Salida de Huesped");
                        break;
                    case 8:
                        Console.WriteLine("8. Mostrar Habitacion mas cara");
                        break;
                    case 9:
                        Console.WriteLine("9. Mostrar la habitación con menor cantidad de noches reservadas");
                        break;
                    case 10:
                        Console.WriteLine("10. Mostrar el valor total estimado de reservaciones");
                        break;
                    case 11:
                        Console.WriteLine("---Hasta Luego---");
                        break;
                    default:
                        Console.WriteLine("----ERROR----");
                        break;
                }
            } while (opcion != 11);
        }
    }
}
