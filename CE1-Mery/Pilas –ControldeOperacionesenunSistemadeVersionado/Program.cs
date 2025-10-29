//Caso de Estudio 1: Pilas – Control de Operaciones en un Sistema de Versionado
/*
 * Proyecto: Pila_Cola_Lista
 * Caso de Estudio 1: Pilas – Control de Operaciones en un Sistema de Versionado
 * * Descripción:
 * Este programa simula un sistema de control de versiones simple usando una Pila (Stack).
 * Permite agregar "acciones" (como "commits" o cambios), deshacer la última
 * acción (Undo/Pop) y ver cuál fue la última acción (Peek), demostrando
 * la lógica LIFO (Last In, First Out).
 */
 

using System;
using System.Collections.Generic;

namespace Pila_Cola_Lista
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Caso de Estudio 1: Pilas – Control de Versionado (Undo) ---");
            Console.WriteLine("-------------------------------------------------------------");

            Stack<string> historialAcciones = new Stack<string>();
            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("\nSeleccione una operación del sistema de versionado:");
                Console.WriteLine("1. Agregar nueva(s) acción(es)");
                Console.WriteLine("2. Deshacer última acción (Undo)");
                Console.WriteLine("3. Visualizar la última modificación (Peek)");
                Console.WriteLine("4. Ver historial completo");
                Console.WriteLine("5. Salir");
                Console.Write("Opción: ");

                string opcion = Console.ReadLine();
                Console.Clear();

                switch (opcion)
                {
                    // --- Caso 1: Agregar Acción (Push) ---
                    case "1":
                        Console.WriteLine("--- Agregar Nueva(s) Acción(es) ---");
                        Console.Write("¿Cuántas acciones deseas registrar esta vez?: ");
                        string cantidadInput = Console.ReadLine();

                        int cantidad;
                        if (int.TryParse(cantidadInput, out cantidad) && cantidad > 0)
                        {
                            for (int i = 0; i < cantidad; i++)
                            {
                                Console.Write($"\nDescribe la acción {i + 1} de {cantidad}: ");
                                string nuevaAccion = Console.ReadLine();

                                if (!string.IsNullOrWhiteSpace(nuevaAccion))
                                {
                                    historialAcciones.Push(nuevaAccion);
                                    // Usamos el helper de éxito (Verde)
                                    EscribirExito($"[Acción registrada]: '{nuevaAccion}'");
                                }
                                else
                                {
                                    // Usamos el helper de error (Rojo)
                                    EscribirError("La descripción no puede estar vacía. Intente de nuevo.");
                                    i--; 
                                }
                            }
                            EscribirExito($"\nSe registraron {cantidad} acciones nuevas con éxito.");
                        }
                        else
                        {
                            // Usamos el helper de error (Rojo)
                            EscribirError("[Error]: Cantidad no válida. Debe ser un número mayor a 0.");
                        }
                        break;

                    // --- Caso 2: Deshacer Acción (Pop) ---
                    case "2":
                        Console.WriteLine("--- Deshacer Última Acción (Undo) ---");

                        if (historialAcciones.Count > 0)
                        {
                            string accionDeshecha = historialAcciones.Pop();
                            // Usamos el helper de éxito (Verde)
                            EscribirExito($"\n[Acción deshecha]: '{accionDeshecha}'");
                            Console.WriteLine("El estado ha sido revertido al cambio anterior.");
                        }
                        else
                        {
                            // Usamos el helper de error (Rojo)
                            EscribirError("\n[Error]: No hay acciones en el historial para deshacer.");
                        }
                        break;

                    // --- Caso 3: Visualizar Última Acción (Peek) ---
                    case "3":
                        Console.WriteLine("--- Visualizar Última Modificación ---");

                        if (historialAcciones.Count > 0)
                        {
                            string ultimaAccion = historialAcciones.Peek();
                            Console.Write("\n[Última acción registrada]: ");
                            // Usamos el helper de info (Cian)
                            EscribirInfo($"'{ultimaAccion}'");
                        }
                        else
                        {
                            // Usamos el helper de info (Cian)
                            EscribirInfo("\n[Info]: El historial de acciones está vacío.");
                        }
                        break;

                    // --- Caso 4: Ver Historial Completo ---
                    case "4":
                        Console.WriteLine("--- Historial Completo de Acciones (LIFO) ---");
                        if (historialAcciones.Count > 0)
                        {
                            Console.WriteLine("(Mostrando desde la más reciente a la más antigua)");
                            foreach (string accion in historialAcciones)
                            {
                                Console.WriteLine($" - {accion}");
                            }
                        }
                        else
                        {
                            // Usamos el helper de info (Cian)
                            EscribirInfo("\n[Info]: El historial de acciones está vacío.");
                        }
                        break;

                    // --- Caso 5: Salir ---
                    case "5":
                        salir = true;
                        Console.WriteLine("Saliendo del simulador de control de versiones...");
                        break;

                    default:
                        // Usamos el helper de error (Rojo)
                        EscribirError("[Error]: Opción no válida. Por favor, intente de nuevo.");
                        break;
                }

                if (!salir)
                {
                    Console.WriteLine("\n...Presione Enter para continuar...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }

        #region Métodos Auxiliares para Colores

        /// <summary>
        /// Escribe un mensaje de error en la consola en color Rojo.
        /// </summary>
        /// <param name="mensaje">El texto a mostrar.</param>
        private static void EscribirError(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(mensaje);
            Console.ResetColor(); // Regresa al color por defecto
        }

        /// <summary>
        /// Escribe un mensaje de éxito en la consola en color Verde.
        /// </summary>
        /// <param name="mensaje">El texto a mostrar.</param>
        private static void EscribirExito(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(mensaje);
            Console.ResetColor();
        }

        /// <summary>
        /// Escribe un mensaje informativo en la consola en color Cian (Azul claro).
        /// </summary>
        /// <param name="mensaje">El texto a mostrar.</param>
        private static void EscribirInfo(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(mensaje);
            Console.ResetColor();
        }

        #endregion
    }
}
