using System;
using System.Collections.Generic;
using System.Linq;

class Libro
{
    public string ISBN { get; set; }
    public string Titulo { get; set; }
    public List<string> Autores { get; set; }
    public List<string> Categorias { get; set; }
    public int? Anio { get; set; }

    public override string ToString()
    {
        return $"ISBN: {ISBN} | \"{Titulo}\" | Autor(es): {string.Join(", ", Autores)} | Categorías: {string.Join(", ", Categorias)} | Año: {Anio}";
    }
}

class Biblioteca
{
    private Dictionary<string, Libro> libros = new Dictionary<string, Libro>();
    private Dictionary<string, HashSet<string>> indiceAutores = new Dictionary<string, HashSet<string>>();
    private Dictionary<string, HashSet<string>> indiceCategorias = new Dictionary<string, HashSet<string>>();

    public bool AgregarLibro(Libro libro)
    {
        if (libros.ContainsKey(libro.ISBN))
            return false;

        libros[libro.ISBN] = libro;

        foreach (var autor in libro.Autores)
        {
            if (!indiceAutores.ContainsKey(autor))
                indiceAutores[autor] = new HashSet<string>();
            indiceAutores[autor].Add(libro.ISBN);
        }

        foreach (var cat in libro.Categorias)
        {
            if (!indiceCategorias.ContainsKey(cat))
                indiceCategorias[cat] = new HashSet<string>();
            indiceCategorias[cat].Add(libro.ISBN);
        }

        return true;
    }

    public bool EliminarLibro(string isbn)
    {
        if (!libros.ContainsKey(isbn))
            return false;

        var libro = libros[isbn];
        libros.Remove(isbn);

        foreach (var autor in libro.Autores)
        {
            indiceAutores[autor].Remove(isbn);
            if (indiceAutores[autor].Count == 0)
                indiceAutores.Remove(autor);
        }

        foreach (var cat in libro.Categorias)
        {
            indiceCategorias[cat].Remove(isbn);
            if (indiceCategorias[cat].Count == 0)
                indiceCategorias.Remove(cat);
        }

        return true;
    }

    public Libro BuscarPorISBN(string isbn)
    {
        return libros.ContainsKey(isbn) ? libros[isbn] : null;
    }

    public List<Libro> BuscarPorAutor(string autor)
    {
        return indiceAutores.ContainsKey(autor)
            ? indiceAutores[autor].Select(isbn => libros[isbn]).ToList()
            : new List<Libro>();
    }

    public List<Libro> BuscarPorCategoria(string categoria)
    {
        return indiceCategorias.ContainsKey(categoria)
            ? indiceCategorias[categoria].Select(isbn => libros[isbn]).ToList()
            : new List<Libro>();
    }

    public List<Libro> ListarTodos()
    {
        return libros.Values.ToList();
    }

    public Dictionary<string, int> ReportePorCategoria()
    {
        return indiceCategorias.ToDictionary(c => c.Key, c => c.Value.Count);
    }

    public Dictionary<string, int> ReportePorAutor()
    {
        return indiceAutores.ToDictionary(a => a.Key, a => a.Value.Count);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Biblioteca biblioteca = new Biblioteca();
        bool continuar = true;

        while (continuar)
        {
            Console.WriteLine("\n=== Biblioteca ===");
            Console.WriteLine("1) Agregar libro");
            Console.WriteLine("2) Eliminar libro");
            Console.WriteLine("3) Buscar por ISBN");
            Console.WriteLine("4) Buscar por Autor");
            Console.WriteLine("5) Buscar por Categoría");
            Console.WriteLine("6) Listar todos");
            Console.WriteLine("7) Reportes");
            Console.WriteLine("0) Salir");
            Console.Write("Opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.Write("ISBN: ");
                    string isbn = Console.ReadLine();
                    Console.Write("Título: ");
                    string titulo = Console.ReadLine();
                    Console.Write("Autores (separados por ;): ");
                    var autores = Console.ReadLine().Split(';');
                    Console.Write("Categorías (separadas por ;): ");
                    var categorias = Console.ReadLine().Split(';');
                    Console.Write("Año (opcional): ");
                    string anioStr = Console.ReadLine();
                    int? anio = int.TryParse(anioStr, out int a) ? a : (int?)null;

                    var libro = new Libro
                    {
                        ISBN = isbn,
                        Titulo = titulo,
                        Autores = new List<string>(autores),
                        Categorias = new List<string>(categorias),
                        Anio = anio
                    };

                    if (biblioteca.AgregarLibro(libro))
                        Console.WriteLine("Libro agregado correctamente.");
                    else
                        Console.WriteLine("El ISBN ya existe.");
                    break;

                case "2":
                    Console.Write("ISBN a eliminar: ");
                    isbn = Console.ReadLine();
                    if (biblioteca.EliminarLibro(isbn))
                        Console.WriteLine("Libro eliminado.");
                    else
                        Console.WriteLine("No encontrado.");
                    break;

                case "3":
                    Console.Write("ISBN: ");
                    isbn = Console.ReadLine();
                    var encontrado = biblioteca.BuscarPorISBN(isbn);
                    Console.WriteLine(encontrado != null ? encontrado.ToString() : "No encontrado.");
                    break;

                case "4":
                    Console.Write("Autor: ");
                    string autor = Console.ReadLine();
                    foreach (var l in biblioteca.BuscarPorAutor(autor))
                        Console.WriteLine(l);
                    break;

                case "5":
                    Console.Write("Categoría: ");
                    string cat = Console.ReadLine();
                    foreach (var l in biblioteca.BuscarPorCategoria(cat))
                        Console.WriteLine(l);
                    break;

                case "6":
                    foreach (var l in biblioteca.ListarTodos())
                        Console.WriteLine(l);
                    break;

                case "7":
                    Console.WriteLine("Reporte por categoría:");
                    foreach (var r in biblioteca.ReportePorCategoria())
                        Console.WriteLine($"  {r.Key}: {r.Value}");
                    Console.WriteLine("Reporte por autor:");
                    foreach (var r in biblioteca.ReportePorAutor())
                        Console.WriteLine($"  {r.Key}: {r.Value}");
                    break;

                case "0":
                    continuar = false;
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }
    }
}

