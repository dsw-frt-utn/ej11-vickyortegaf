using System.Threading.Tasks.Dataflow;

namespace Dsw2026Ej11.Collections;

public class CasoDictionary
{
    //Crear un diccionario donde la clave sea el legajo y el valor el alumno
    private Dictionary<int, string> _alumnos;

    public CasoDictionary() { 
        _alumnos = new Dictionary<int, string>();
    }

    //Incluir un método para agregar un alumno al diccionario
    public bool AgregarAlumnos(int legajo, string alumno)
    {
        if (!_alumnos.ContainsKey(legajo))
        {
            _alumnos.Add(legajo, alumno);
            return true;
        }
        else
        {
            return false;
        }
    }

    //Incluir un método para buscar un alumno utilizando la clave
    public string BuscarAlumno(int legajo)
    {
        if(_alumnos.TryGetValue(legajo, out string? alumnoEncontrado))
        {
            return alumnoEncontrado;
        }
        else
        {
            return "Alumno no encontrado";
        }
    }
    //metodo retornar diccionario
    public Dictionary<int, string> Diccionario()
    {
        return _alumnos;
    }
    
    //Incluir un método para eliminar un alumno utilizando la clave
    public bool EliminarAlumno(int legajo)
    {
        return _alumnos.Remove(legajo);
    }
}
