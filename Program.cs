using System;

namespace ControlAcademico
{
    // Clase que representa a un alumno
    class Alumno
    {
        public int Codigo { get; set; }
        public string NombreCompleto { get; set; } = "";
        public string Direccion { get; set; } = "";

        // Arreglo para almacenar exactamente 3 teléfonos
        public string[] NumerosTelefonicos { get; set; } = new string[3];

        public void RegistrarTelefonos()
        {
            for (int i = 0; i < NumerosTelefonicos.Length; i++)
            {
                Console.Write($"Ingrese el número telefónico {i + 1}: ");
                NumerosTelefonicos[i] = Console.ReadLine() ?? "";
            }
        }

        public void MostrarInformacion()
        {
            Console.WriteLine("\n--- Información del Alumno ---");
            Console.WriteLine($"Código: {Codigo}");
            Console.WriteLine($"Nombre: {NombreCompleto}");
            Console.WriteLine($"Dirección: {Direccion}");

            Console.WriteLine("Teléfonos registrados:");
            for (int i = 0; i < NumerosTelefonicos.Length; i++)
            {
                Console.WriteLine($"- Teléfono {i + 1}: {NumerosTelefonicos[i]}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Alumno alumno = new Alumno();

            Console.WriteLine("=== Registro de Estudiante (C#) ===");

            // Declaramos la variable fuera del while para que exista después
            int codigo;

            Console.Write("Ingrese el código del alumno (solo números): ");
            while (!int.TryParse(Console.ReadLine(), out codigo))
            {
                Console.Write("Entrada inválida. Ingrese SOLO números para el código: ");
            }
            alumno.Codigo = codigo;

            Console.Write("Ingrese el nombre completo: ");
            alumno.NombreCompleto = Console.ReadLine() ?? "";

            Console.Write("Ingrese la dirección: ");
            alumno.Direccion = Console.ReadLine() ?? "";

            alumno.RegistrarTelefonos();
            alumno.MostrarInformacion();

            Console.WriteLine("\nPrograma finalizado. Presione cualquier tecla para salir.");
            Console.ReadKey();
        }
    }
}

