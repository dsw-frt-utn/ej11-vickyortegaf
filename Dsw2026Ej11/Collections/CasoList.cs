namespace Dsw2026Ej11.Collections;

using System.Collections.Generic;


public class CasoList
{
    //Crear un campo que represente una lista de alumnos (List<>)
    private List<string> _alumnos;

    public CasoList()
    {
        _alumnos = new List<string>();
    }
    //Incluir un método para agregar alumnos a la lista
    public void AgregarAlumno(string alumno)
    {
        _alumnos.Add(alumno);
    }

    //Incluir un método para retornar la lista
    public List<string> ObtenerLista()
    {
        return _alumnos;
    }

    //Incluir un método para buscar un alumno por nombre
    public bool BuscarAlumno(string alumno)
    {
        return _alumnos.Contains(alumno);
    }

    //Incluir un método para eliminar un alumno (debe recibir un alumno)
    public bool EliminarAlumno(string alumno)
    {
        return _alumnos.Remove(alumno);
    }
    //Incluir un método para eliminar un alumno en una determinada posición de la lista
    public bool EliminarPorPosicion(int indice)
    {
        if (indice >= 0 && indice < _alumnos.Count)
        {
            _alumnos.RemoveAt(indice);
            return true;
        }
        else
        {
            return false;
        }

    }


}
