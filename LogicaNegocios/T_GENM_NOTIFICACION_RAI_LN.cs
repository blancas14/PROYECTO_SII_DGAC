using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_NOTIFICACION_RAI_LN
    {
        public List<T_GENM_NOTIFICACION_RAI> prd_pag_notificacion_rai(int Id_Persona_Juridica, string Id_Numero, int Id_Anio, int NumPag, int CantRegxPag)
        {
            return new T_GENM_NOTIFICACION_RAI_DA().prd_pag_notificacion_rai(Id_Persona_Juridica, Id_Numero, Id_Anio, NumPag, CantRegxPag);
        }
        public T_GENM_NOTIFICACION_RAI prd_detalle_notificacion_rai(string Index)
        {
            return new T_GENM_NOTIFICACION_RAI_DA().prd_detalle_notificacion_rai(Index);
        }
        public List<T_GENM_USUARIO> prd_get_correo_rai(int Id_Persona_Juridica)
        {
            return new T_GENM_NOTIFICACION_RAI_DA().prd_get_correo_rai(Id_Persona_Juridica);
        }
        public T_GENM_NOTIFICACION_RAI prd_get_reporte_rai(string Index)
        {
            return new T_GENM_NOTIFICACION_RAI_DA().prd_get_reporte_rai(Index);
        }
        public List<T_GENM_NOTIFICACION_RAI> prd_get_notificacion_rai(int Id_Persona_Juridica)
        {
            return new T_GENM_NOTIFICACION_RAI_DA().prd_get_notificacion_rai(Id_Persona_Juridica);
        }
        public Dictionary<string, object> prd_update_expediente_rai(T_GENM_NOTIFICACION_RAI objNotificacion)
        {
            return new T_GENM_NOTIFICACION_RAI_DA().prd_update_expediente_rai(objNotificacion);
        }
    }
}
