using Dsw2026Ej11.Collections;

namespace Dsw2026Ej11.Tests;


internal class Ejemplos
{
    public static void EjemploList()
    {
        CasoList lista = new CasoList();

        // Agregar 3 alumnos a la lista
        lista.AgregarAlumno("Victoria");
        lista.AgregarAlumno("Sofia");
        lista.AgregarAlumno("Juan");

        // Listar por consola los alumnos
        Console.WriteLine("Lista de Alumnos");
        foreach (string alumno in lista.ObtenerLista())
        {
            Console.WriteLine(alumno);
        }

        // Buscar por nombre un alumno que exista y mostrar por consola
        bool existe = lista.BuscarAlumno("Victoria");
        if (existe)
        {
            Console.WriteLine("\nAlumna Victoria encontrada");
        }

        // Buscar por nombre un alumno que no exista y mostrar por consola el texto "No existe"
        bool noexiste = lista.BuscarAlumno("Pedro");
        if (!noexiste)
        {
            Console.WriteLine("Alumno Pedro no existe");
        }

        // Eliminar el primer elemento de la lista y listar por consola los alumnos
        lista.EliminarPorPosicion(0);
        Console.WriteLine("\nLista actualizada");

        foreach (string alumno in lista.ObtenerLista())
        {
            Console.WriteLine(alumno);
        }

    }

  
    public static void EjemploDictionary()
    {
        CasoDictionary _diccionario = new CasoDictionary();

        // Agregar 3 alumnos al diccionario
        _diccionario.AgregarAlumnos(60847, "Victoria");
        _diccionario.AgregarAlumnos(60321, "Juan");
        _diccionario.AgregarAlumnos(57892, "Sofia");

        // Listar por consola los alumnos
        Console.WriteLine("Diccionario");
        foreach (var par in _diccionario.Diccionario())
        {
            Console.WriteLine($"Legajo: {par.Key} - Alumno: {par.Value}");
        }

        // Buscar un alumno por clave y mostrar por consola
        string alumnoBuscado = _diccionario.BuscarAlumno(60847);
        Console.WriteLine($"\nBuscando legajo 60847: {alumnoBuscado}");

        // Buscar un alumno por clave, pero que no exista, y mostrar por consola el texto "No existe"
        string alumnoFalso = _diccionario.BuscarAlumno(100);

        if (alumnoFalso == "Alumno no encontrado")
        {
            Console.WriteLine("\nBuscando Legajo 100: no existe");
        }

        // Eliminar un alumno por clave y listar por consola los alumnos
        _diccionario.EliminarAlumno(60321);
        Console.WriteLine("\nDiccionario actualizado");
        foreach (var par in _diccionario.Diccionario())
        {
            Console.WriteLine($"Legajo: {par.Key} - Alumno: {par.Value}");
        }    
    }

    
    public static void EjemploLinq()
    {
        List<Libro> listaDePrueba = new List<Libro>
        {
            new Libro { Id = 20, Titulo = "El Principito", Precio = 25000 },
            new Libro { Id = 67, Titulo = "Los ojos del perro siberiano", Precio = 10000 },
            new Libro { Id = 39, Titulo = "Mujercitas", Precio = 45000 },
            new Libro { Id = 5,  Titulo = "Hamlet", Precio = 90000 }
        };

        CasoLinq linq = new CasoLinq(listaDePrueba);

        //Realizar una llamada a cada método definido en CasoLinq y mostar por consola según corresponda

        // 1. Obtener el primer libro
        Console.WriteLine($"Primer libro: {linq.GetPrimero()?.Titulo}");

        // 2. Obtener el último libro
        Console.WriteLine($"Último libro: {linq.GetUltimo()?.Titulo}");

        // 3. Obtener la suma de precios
        Console.WriteLine($"Total de precios: {linq.GetTotalPrecios():C}");

        // 4. Obtener el promedio de precios
        Console.WriteLine($"Promedio de precios: {linq.GetPromedioPrecios():C}");

        // 5. Obtener la lista de libros con Id mayor a 15
        Console.WriteLine("Libros con Id mayor a 15:");
        foreach (var libro in linq.GetListById())
        {
            Console.WriteLine($"{libro.Titulo}, Id: {libro.Id}");
        }

        // 6. Obtener una lista de cada libro con su título y precio en formato moneda
        Console.WriteLine("Textos con título y precio:");
        foreach (var texto in linq.GetLibros())
        {
            Console.WriteLine($"{texto}");
        }

        // 7. Obtener el libro con el precio más alto
        Console.WriteLine($"Libro más caro: {linq.GetMayorPrecio()?.Titulo}");

        // 8. Obtener el libro con el precio más bajo
        Console.WriteLine($"Libro más barato: {linq.GetMenorPrecio()?.Titulo}");

        // 9. Obtener los libros cuyo precio sea mayor al promedio
        Console.WriteLine("Libros con precio mayor al promedio:");
        foreach (var libro in linq.GetMayorPromedio())
        {
            Console.WriteLine($"{libro.Titulo}, {libro.Precio:C}");
        }

        // 10. Obtener los libros ordenados por título de forma descendente
        Console.WriteLine("Libros ordenados alfabéticamente:");
        foreach (var libro in linq.GetOrdenadosPorTituloDescendente())
        {
            Console.WriteLine($"{libro.Titulo}");
        }
    }
}
