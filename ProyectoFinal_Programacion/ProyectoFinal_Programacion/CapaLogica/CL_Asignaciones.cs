using ProyectoFinal_Programacion.CapaDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ProyectoFinal_Programacion.CapaLogica
{
    public class CL_Asignaciones
    {
        public static DataTable Listar()
        {
            return CD_Asignaciones.Listar();
        }

        public static void Insertar(int reparacionId, int tecnicoId, DateTime fechaAsignacion)
        {
            CD_Asignaciones.Insertar(reparacionId, tecnicoId, fechaAsignacion);
        }

        public static void Actualizar(int asignacionId, int reparacionId, int tecnicoId, DateTime fechaAsignacion)
        {
            CD_Asignaciones.Actualizar(asignacionId, reparacionId, tecnicoId, fechaAsignacion);
        }

        public static void Eliminar(int asignacionId)
        {
            CD_Asignaciones.Eliminar(asignacionId);
        }
    }
}