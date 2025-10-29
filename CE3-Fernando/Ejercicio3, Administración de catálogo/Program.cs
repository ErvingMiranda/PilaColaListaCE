/*Caso de Estudio 3: Listas – Administración de un Catálogo de Software Universitario
En la facultad de Arquitectura e Ingeniería, el área de soporte técnico gestiona un catálogo digital con todos los programas disponibles en los laboratorios
(como Visual Studio, SQL Server, AutoCAD, etc.). Para mantener actualizado este catálogo, se requiere una lista dinámica que permita agregar nuevos programas, 
eliminar versiones obsoletas, buscar software por nombre y mostrar la lista completa.
El caso propone que los estudiantes desarrollen en C# un programa que use una lista de elementos para representar los programas registrados, con atributos como Id, 
Nombre y Versión. El objetivo es que comprendan cómo las listas permiten manipular colecciones de datos de forma flexible, facilitando operaciones de mantenimiento, 
búsqueda y actualización. Este caso vincula la teoría con una aplicación real de administración tecnológica dentro de los sistemas informáticos universitarios.*/
using System;
using System.Collections.Generic;
using System.Linq;

class ProgramaSoftware //estructura de los programas
{
    // Id ahora es string para permitir el formato #DDD (ej: #043)
    public string Id { get; set; }
    public string Nombre { get; set; }
    public string Laboratorio { get; set; }
    public string Lenguaje { get; set; }
    public string Version { get; set; }

    public override string ToString() //formato de salida
    {
        return $"Id: {Id}, Nombre: {Nombre}, Laboratorio: {Laboratorio}, Lenguaje: {Lenguaje}, Versión: {Version}";
    }
}

class CatalogoSoftware //gestiona la lista de programas
{
    private readonly List<ProgramaSoftware> programas = new(); //lista de programas

    public bool ExisteId(string idFormateado)
        => programas.Any(p => string.Equals(p.Id, idFormateado, StringComparison.OrdinalIgnoreCase)); //verifica si existe el id

    public bool AgregarPrograma(ProgramaSoftware programa) 
    {
        if (ExisteId(programa.Id)) return false; //verifica si existe el id
        programas.Add(programa);
        return true;
    }

    public bool EliminarProgramaPorId(string idFormateado) //elimina programa por id
    {
        var programa = programas.FirstOrDefault(p => string.Equals(p.Id, idFormateado, StringComparison.OrdinalIgnoreCase)); //busca el programa por id
        if (programa != null) //si lo encuentra, lo elimina
        {
            programas.Remove(programa);
            return true;
        }
        return false;
    }

    public List<ProgramaSoftware> BuscarPorId(string idFormateado) //Todo este bloque son funciones que se usarán para buscar programas por diferentes atributos
        => programas.Where(p => string.Equals(p.Id, idFormateado, StringComparison.OrdinalIgnoreCase)).ToList();//todos se aseguran que coincidan con lo que se va a buscar mas adelante

    public List<ProgramaSoftware> BuscarPorNombre(string nombre)
        => programas.Where(p => p.Nombre?.Contains(nombre, StringComparison.OrdinalIgnoreCase) == true).ToList();

    public List<ProgramaSoftware> BuscarPorLaboratorio(string laboratorio)
        => programas.Where(p => string.Equals(p.Laboratorio, laboratorio, StringComparison.OrdinalIgnoreCase)).ToList();

    public List<ProgramaSoftware> BuscarPorLenguaje(string lenguaje)
        => programas.Where(p => string.Equals(p.Lenguaje, lenguaje, StringComparison.OrdinalIgnoreCase)).ToList();

    public List<ProgramaSoftware> BuscarPorVersion(string version)
        => programas.Where(p => p.Version?.Contains(version, StringComparison.OrdinalIgnoreCase) == true).ToList();

    // Muestra el catálogo en formato tabla (todo)
    public void MostrarCatalogo() => MostrarCatalogo(programas);

    // Muestra cualquier lista en formato tabla (filtrados)
    public void MostrarCatalogo(IEnumerable<ProgramaSoftware> lista)
    {
        var items = lista?.ToList() ?? new List<ProgramaSoftware>(); //convierte la lista para detectar si está vacía
        if (items.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("No hay resultados.");
            Console.ResetColor();
            return;
        }
        // Definir los encabezados y calcular anchos de columna para saber como insertar los - para darle formato tabla
        var headers = new[] { "Id", "Nombre", "Laboratorio", "Lenguaje", "Versión" }; //encabezados de la tabla cuando se imprima el catálogo

        int wId = Math.Max(headers[0].Length, items.Max(p => p.Id?.Length ?? 0)); //wId, wNom, wLab, wLang, wVer: son los anchos (en caracteres) de cada columna.
        int wNom = Math.Min(30, Math.Max(headers[1].Length, items.Max(p => p.Nombre?.Length ?? 0))); //items.Max(p => p.Campo?.Length ?? 0): longitud del valor más largo en esa columna para tomarla com estandar, así no quedan cuadros disparejos
        int wLab = Math.Min(22, Math.Max(headers[2].Length, items.Max(p => p.Laboratorio?.Length ?? 0)));//Math.Max(headers[i].Length, …): asegura que el ancho sea al menos tan grande como el encabezado.
        int wLang = Math.Min(12, Math.Max(headers[3].Length, items.Max(p => p.Lenguaje?.Length ?? 0)));//Math.Min(limite, …): limita el ancho máximo para que la tabla no se haga enorme.
        int wVer = Math.Min(12, Math.Max(headers[4].Length, items.Max(p => p.Version?.Length ?? 0)));

        string SepLine() //Con las distancias calculadas, esta función genera una línea separadora para la tabla.
        {
            var widths = new[] { wId, wNom, wLab, wLang, wVer };
            return "+" + string.Join("+", widths.Select(w => new string('-', w + 2))) + "+"; //Agrega - dependiendo las distancias calculadas y las une con +
        }

        static string Ajustar(string? v, int w) //Ajusta el texto para que encaje en el ancho de la celda, truncando si es necesario y añadiendo espacios.
        {
            v ??= ""; //si es nulo, lo convierte en cadena vacía
            if (v.Length > w) return v[..Math.Max(0, w - 1)] + "…";//trunca la palabra y añade "…" si es más largo que el ancho, para no hacer una celda demasiado ancha
            return v.PadRight(w);//si es más corto, añade espacios a la derecha
        }

        void EscribirFila(params (string val, int w)[] celdas)
        {
            Console.Write("|");
            foreach (var (val, w) in celdas) //itera por cada celda y escribe un | antes y después de cada celda
            {
                Console.Write($" {Ajustar(val, w)} |"); //ajusta el valor al ancho correspondiente
            }
            Console.WriteLine(); //salto de línea al final de la fila
        }

        Console.WriteLine(SepLine());
        EscribirFila((headers[0], wId), (headers[1], wNom), (headers[2], wLab), (headers[3], wLang), (headers[4], wVer)); //escribe los encabezados
        Console.WriteLine(SepLine()); //línea separadora después de los encabezados
        foreach (var p in items) //itera por cada programa y escribe sus datos en una fila
        {
            EscribirFila((p.Id, wId), (p.Nombre, wNom), (p.Laboratorio, wLab), (p.Lenguaje, wLang), (p.Version, wVer));
        }
        Console.WriteLine(SepLine());//línea separadora al final de la tabla
    }
}

class Program
{
    static void Main()
    {
        Console.Clear();
        var catalogo = new CatalogoSoftware();
        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n--- Menú de Administración de Catálogo ---");
            Console.WriteLine("1. Agregar programa");
            Console.WriteLine("2. Eliminar programa por Id");
            Console.WriteLine("3. Buscar con filtro");
            Console.WriteLine("4. Mostrar catálogo completo");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    string id = LeerIdFormateado();

                    // Validación temprana de Id duplicado
                    if (catalogo.ExisteId(id))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Ya existe un programa con Id {id}. Ingrese otro Id.");
                        Console.ResetColor();
                        PausaYLimpiar();
                        break;
                    }

                    string nombre = LeerTextoNoVacio("Ingrese el nombre: ");
                    string laboratorio = LeerLaboratorio();
                    string lenguaje = LeerLenguaje();
                    string version = LeerTextoNoVacio("Ingrese la versión: ");

                    var nuevo = new ProgramaSoftware //crea nuevo programa
                    {
                        Id = id,
                        Nombre = nombre,
                        Laboratorio = laboratorio,
                        Lenguaje = lenguaje,
                        Version = version
                    };

                    if (catalogo.AgregarPrograma(nuevo))
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Programa agregado correctamente.");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"No se pudo agregar: el Id {id} ya existe.");
                        Console.ResetColor();
                    }

                    PausaYLimpiar();
                    break;

                case "2":
                    string idEliminar = LeerIdFormateado("Ingrese el Id del programa a eliminar (3 dígitos o con '#'): ");
                    if (catalogo.EliminarProgramaPorId(idEliminar))
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Programa eliminado.");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Programa no encontrado.");
                        Console.ResetColor();
                    }
                    PausaYLimpiar();
                    break;

                case "3":
                    BuscarConFiltro(catalogo);
                    PausaYLimpiar();
                    break;

                case "4":
                    Console.WriteLine("Catálogo completo:");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    catalogo.MostrarCatalogo();
                    Console.ResetColor();
                    PausaYLimpiar();
                    break;

                case "5":
                    salir = true;
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("Saliendo...");
                    Console.ResetColor();
                    break;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Opción no válida.");
                    Console.ResetColor();
                    PausaYLimpiar();
                    break;
            }
        }
    }

    static void BuscarConFiltro(CatalogoSoftware catalogo)
    {
        Console.WriteLine("\n--- Buscar con filtro ---");
        Console.WriteLine("1) Por Id");
        Console.WriteLine("2) Por Nombre");
        Console.WriteLine("3) Por Laboratorio");
        Console.WriteLine("4) Por Lenguaje");
        Console.WriteLine("5) Por Versión");
        Console.Write("Seleccione el atributo de búsqueda: ");
        string? op = Console.ReadLine()?.Trim();

        List<ProgramaSoftware> resultados = new();

        switch (op)
        {
            case "1":
                string id = LeerIdFormateado("Ingrese el Id a buscar (3 dígitos o con '#'): ");
                resultados = catalogo.BuscarPorId(id);
                break;

            case "2":
                string nombre = LeerTextoNoVacio("Texto a buscar en Nombre: ");
                resultados = catalogo.BuscarPorNombre(nombre);
                break;

            case "3":
                string lab = LeerLaboratorio();
                resultados = catalogo.BuscarPorLaboratorio(lab);
                break;

            case "4":
                string lang = LeerLenguaje();
                resultados = catalogo.BuscarPorLenguaje(lang);
                break;

            case "5":
                string ver = LeerTextoNoVacio("Texto a buscar en Versión: ");
                resultados = catalogo.BuscarPorVersion(ver);
                break;

            default:
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Opción no válida.");
                Console.ResetColor();
                return;
        }

        if (resultados.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("No se encontraron programas con ese filtro.");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("\nResultados:");
            Console.ForegroundColor = ConsoleColor.Cyan;
            catalogo.MostrarCatalogo(resultados);
            Console.ResetColor();
        }
    }

    // Espera una tecla y limpia la pantalla
    static void PausaYLimpiar()
    {
        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey(true);
        Console.Clear();
    }

    // Lee un Id de 3 dígitos (000-999) y lo devuelve formateado como #DDD
    static string LeerIdFormateado(string mensaje = "Ingrese el Id (3 dígitos 000-999): ")
    {
        while (true)
        {
            Console.Write(mensaje);
            string? entrada = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(entrada))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("El Id no puede estar vacío.");
                Console.ResetColor();
                continue;
            }

            // Permite que el usuario escriba con o sin '#'
            if (entrada.StartsWith("#"))
            {
                entrada = entrada[1..];
            }

            // Debe tener exactamente 3 dígitos y no negativos
            if (entrada.Length == 3 && entrada.All(char.IsDigit))
            {
                // Validación de rango 000-999 implícita por los 3 dígitos
                return $"#{entrada}";
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Id inválido. Debe ingresar exactamente 3 dígitos (ejemplo: 173).");
            Console.ResetColor();
        }
    }

    // Lee un texto no vacío
    static string LeerTextoNoVacio(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(texto))
                return texto.Trim();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("El valor no puede estar vacío.");
            Console.ResetColor();
        }
    }

    // Opción múltiple para Laboratorio
    static string LeerLaboratorio()
    {
        while (true)
        {
            Console.WriteLine("Seleccione el laboratorio:");
            Console.WriteLine("  1) Visual Studio");
            Console.WriteLine("  2) SQL Server");
            Console.WriteLine("  3) AutoCAD");
            Console.WriteLine("  4) Visual Studio Code");
            Console.Write("Opción: ");
            string? opcion = Console.ReadLine()?.Trim();

            switch (opcion)
            {
                case "1": return "Visual Studio";
                case "2": return "SQL Server";
                case "3": return "AutoCAD";
                case "4": return "Visual Studio Code";
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Opción no válida. Intente nuevamente.");
                    Console.ResetColor();
                    break;
            }
        }
    }

    // Opción múltiple para Lenguaje
    static string LeerLenguaje()
    {
        while (true)
        {
            Console.WriteLine("Seleccione el lenguaje de programación:");
            Console.WriteLine("  1) C#");
            Console.WriteLine("  2) C++");
            Console.WriteLine("  3) Python");
            Console.WriteLine("  4) Java");
            Console.WriteLine("  5) HTML");
            Console.Write("Opción: ");
            string? opcion = Console.ReadLine()?.Trim();

            switch (opcion)
            {
                case "1": return "C#";
                case "2": return "C++";
                case "3": return "Python";
                case "4": return "Java";
                case "5": return "HTML";
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Opción no válida. Intente nuevamente.");
                    Console.ResetColor();
                    break;
            }
        }
    }
}