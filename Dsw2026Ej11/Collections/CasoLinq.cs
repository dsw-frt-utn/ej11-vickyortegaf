using Dsw2026Ej11.Domain;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Dsw2026Ej11.Collections;

public class Libro
{
    public int Id { get; set; }
    public string? Titulo { get; set; }
    public decimal Precio { get; set; }
}

public class CasoLinq
{
    private IEnumerable<Libro> _libros;

    public CasoLinq(IEnumerable<Libro> libros)
    {
        _libros = libros;
    }

    // 1. Obtener el primer libro (GetPrimero)
    public Libro? GetPrimero()
    {
        return _libros.FirstOrDefault();
    }

    // 2. Obtener el último libro (GetUltimo)
    public Libro? GetUltimo()
    {
        return _libros.LastOrDefault();
    }

    // 3. Obtener la suma de precios(GetTotalPrecios)
    public decimal GetTotalPrecios()
    {
        return _libros.Sum(libro => libro.Precio);
    }

    // 4. Obtener el promedio de precios (GetPromedioPrecios)
    public decimal GetPromedioPrecios()
    {
        if (_libros.Any())
        {
            return _libros.Average(libro => libro.Precio);
        }
        return 0;
    }

    // 5. Obtener la lista de libros con Id mayor a 15 (GetListById)
    public IEnumerable<Libro> GetListById()
    {
        return _libros.Where(libro => libro.Id > 15);
    }

    // 6. Obtener una lista de cada libro con su título y precio en formato moneda (GetLibros) (debe retornar una lista de string)
    public IEnumerable<string> GetLibros()
    {
        return _libros.Select(libro => $"{libro.Titulo} - {libro.Precio:C}");
    }

    //  7. Obtener el libro con el precio más alto (GetMayorPrecio)
    public Libro? GetMayorPrecio()
    {
        return _libros.OrderByDescending(libro => libro.Precio).FirstOrDefault();
    }

    // 8. Obtener el libro con el precio más bajo (GetMenorPrecio)
    public Libro? GetMenorPrecio()
    {
        return _libros.OrderBy(libro => libro.Precio).FirstOrDefault();
    }

    // 9. Obtener los libros cuyo precio sea mayor al promedio(GetMayorPromedio)
    public IEnumerable<Libro> GetMayorPromedio()
    {
        decimal promedio = _libros.Average(libro => libro.Precio);
        return _libros.Where(libro => libro.Precio > promedio);
    }

    // 10. Obtener los libros ordenados por título de forma descendente
    public IEnumerable<Libro> GetOrdenadosPorTituloDescendente()
    {
        return _libros.OrderByDescending(libro => libro.Titulo);
    }
}
