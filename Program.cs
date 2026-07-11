using System;
using System.Collections.Generic;

namespace AsignacionAsientos
{
    class Persona
    {
        public string Nombre { get; set; }
        public int Asiento { get; set; }

        public Persona(string nombre, int asiento)
        {
            Nombre = nombre;
            Asiento = asiento;
        }
    }

    class SistemaAsientos
    {
        private Queue<Persona> cola = new Queue<Persona>();
        private int capacidad = 30;
        private int siguienteAsiento = 1;

        public void RegistrarPersona(string nombre)
        {
            if (cola.Count >= capacidad)
            {
                Console.WriteLine("\nTodos los asientos han sido vendidos.");
                return;
            }

            Persona persona = new Persona(nombre, siguienteAsiento);
            cola.Enqueue(persona);

            Console.WriteLine($"Asiento #{siguienteAsiento} asignado a {nombre}");
            siguienteAsiento++;
        }

        public void MostrarAsientos()
        {
            Console.WriteLine("\n========== LISTADO DE ASIENTOS ==========");

            if (cola.Count == 0)
            {
                Console.WriteLine("No existen registros.");
                return;
            }

            foreach (Persona persona in cola)
            {
                Console.WriteLine($"Asiento {persona.Asiento} -> {persona.Nombre}");
            }
        }

        public void ConsultarAsiento(int numero)
        {
            foreach (Persona persona in cola)
            {
                if (persona.Asiento == numero)
                {
                    Console.WriteLine($"\nAsiento {numero}: {persona.Nombre}");
                    return;
                }
            }

            Console.WriteLine("\nEse asiento aún no ha sido asignado.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            SistemaAsientos sistema = new SistemaAsientos();

            int opcion;

            do
            {
                Console.WriteLine("\n===============================");
                Console.WriteLine(" SISTEMA DE ASIGNACIÓN");
                Console.WriteLine("===============================");
                Console.WriteLine("1. Registrar persona");
                Console.WriteLine("2. Mostrar todos los asientos");
                Console.WriteLine("3. Consultar asiento");
                Console.WriteLine("4. Salir");

                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = 0;
                }

                switch (opcion)
                {
                    case 1:

                        Console.Write("Nombre: ");
                        string nombre = Console.ReadLine();

                        sistema.RegistrarPersona(nombre);

                        break;

                    case 2:

                        sistema.MostrarAsientos();

                        break;

                    case 3:

                        Console.Write("Número de asiento: ");

                        int numero;

                        if (int.TryParse(Console.ReadLine(), out numero))
                        {
                            sistema.ConsultarAsiento(numero);
                        }

                        break;

                    case 4:

                        Console.WriteLine("\nPrograma finalizado.");

                        break;

                    default:

                        Console.WriteLine("\nOpción incorrecta.");

                        break;
                }

            } while (opcion != 4);
        }
    }
}
