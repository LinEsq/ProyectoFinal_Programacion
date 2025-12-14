using ProyectoFinal_Programacion.CapaDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ProyectoFinal_Programacion.CapaLogica
{
    public static class CL_Reparaciones
    {
        // LISTAR
        public static DataTable Listar()
        {
            CD_Reparaciones datos = new CD_Reparaciones();
            return datos.Listar();
        }

        // INSERTAR
        public static void Insertar(int equipoID, DateTime fechaSolicitud, string estado)
        {
            CD_Reparaciones datos = new CD_Reparaciones
            {
                EquipoID = equipoID,
                FechaSolicitud = fechaSolicitud,
                Estado = estado
            };

            datos.Insertar();
        }

        // ACTUALIZAR
        public static void Actualizar(int reparacionID, int equipoID, DateTime fechaSolicitud, string estado)
        {
            CD_Reparaciones datos = new CD_Reparaciones
            {
                ReparacionID = reparacionID,
                EquipoID = equipoID,
                FechaSolicitud = fechaSolicitud,
                Estado = estado
            };

            datos.Actualizar();
        }

        // ELIMINAR
        public static void Eliminar(int reparacionID)
        {
            CD_Reparaciones datos = new CD_Reparaciones();
            datos.Eliminar(reparacionID);
        }
    }
}