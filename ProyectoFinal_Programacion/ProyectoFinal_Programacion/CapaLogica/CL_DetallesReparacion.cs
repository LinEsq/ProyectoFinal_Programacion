using ProyectoFinal_Programacion.CapaDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ProyectoFinal_Programacion.CapaLogica
{
    public static class CL_DetallesReparacion
    {
        public static DataTable Listar(int reparacionID)
        {
            CD_DetallesReparacion datos = new CD_DetallesReparacion();
            return datos.Listar(reparacionID);
        }

        public static void Insertar(int reparacionID, string descripcion,
                                    DateTime? fechaInicio, DateTime? fechaFin)
        {
            CD_DetallesReparacion datos = new CD_DetallesReparacion
            {
                ReparacionID = reparacionID,
                Descripcion = descripcion,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin
            };

            datos.Insertar();
        }

        public static void Actualizar(int detalleID, int reparacionID, string descripcion,
                                      DateTime? fechaInicio, DateTime? fechaFin)
        {
            CD_DetallesReparacion datos = new CD_DetallesReparacion
            {
                DetalleID = detalleID,
                ReparacionID = reparacionID,
                Descripcion = descripcion,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin
            };

            datos.Actualizar();
        }

        public static void Eliminar(int detalleID)
        {
            CD_DetallesReparacion datos = new CD_DetallesReparacion();
            datos.Eliminar(detalleID);
        }
    }
}