using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GEND_PV_FILE_SOLICITUD_PERM_LN
    {
        public T_GEND_PV_FILE_SOLICITUD_PERM Prd_Obtener_File_Solicitud_Permiso(T_GEND_PV_FILE_SOLICITUD_PERM o_GEND_PV_FILE_SOLICITUD_PERM)
        {
            return new T_GEND_PV_FILE_SOLICITUD_PERM_DA().Prd_Obtener_File_Solicitud_Permiso(o_GEND_PV_FILE_SOLICITUD_PERM);
        }
        public Dictionary<string, object> Prd_Actualizar_File_Solicitud_Permiso(T_GEND_PV_FILE_SOLICITUD_PERM o_GEND_PV_FILE_SOLICITUD_PERM)
        {
            return new T_GEND_PV_FILE_SOLICITUD_PERM_DA().Prd_Actualizar_File_Solicitud_Permiso(o_GEND_PV_FILE_SOLICITUD_PERM);
        }       
    }
}
