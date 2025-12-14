using ProyectoFinal_Programacion.CapaDatos;
using System.Data;

namespace ProyectoFinal_Programacion.CapaLogica
{
    public class CL_Tecnicos
    {
        public static DataTable Listar()
        {
            return CD_Tecnicos.Listar();
        }

        public static void Insertar(string nombre, string especialidad)
        {
            CD_Tecnicos.Insertar(nombre, especialidad);
        }

        public static void Actualizar(int tecnicoId, string nombre, string especialidad)
        {
            CD_Tecnicos.Actualizar(tecnicoId, nombre, especialidad);
        }

        public static void Eliminar(int tecnicoId)
        {
            CD_Tecnicos.Eliminar(tecnicoId);
        }
    }
}