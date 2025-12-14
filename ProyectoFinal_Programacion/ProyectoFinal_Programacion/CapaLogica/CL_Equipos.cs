using ProyectoFinal_Programacion.CapaDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ProyectoFinal_Programacion.CapaLogica
{
    public static class CL_Equipos
    {
        public static DataTable Listar()
        {
            CD_Equipos datos = new CD_Equipos();
            return datos.Listar();
        }

        public static void Insertar(string tipoEquipo, string modelo, int usuarioID)
        {
            CD_Equipos datos = new CD_Equipos
            {
                TipoEquipo = tipoEquipo,
                Modelo = modelo,
                UsuarioID = usuarioID
            };

            datos.Insertar();
        }

        public static void Actualizar(int equipoID, string tipoEquipo, string modelo, int usuarioID)
        {
            CD_Equipos datos = new CD_Equipos
            {
                EquipoID = equipoID,
                TipoEquipo = tipoEquipo,
                Modelo = modelo,
                UsuarioID = usuarioID
            };

            datos.Actualizar();
        }

        public static void Eliminar(int equipoID)
        {
            CD_Equipos datos = new CD_Equipos();
            datos.Eliminar(equipoID);
        }
    }
}