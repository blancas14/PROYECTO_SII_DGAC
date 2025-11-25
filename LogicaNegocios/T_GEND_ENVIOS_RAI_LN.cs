using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GEND_ENVIOS_RAI_LN
    {
        public Dictionary<string, object> prd_inserta_notificacion_rai(T_GEND_ENVIOS_RAI objBandeja, XElement xEleArchivo)
        {
            return new T_GEND_ENVIOS_RAI_DA().prd_inserta_notificacion_rai(objBandeja, xEleArchivo);
        }
        public List<T_GEND_ENVIOS_RAI> prd_select_bandeja_rai(string Index)
        {
            return new T_GEND_ENVIOS_RAI_DA().prd_select_bandeja_rai(Index);
        }
        public Dictionary<string, object> prd_registrar_mensaje_rai(T_GEND_ENVIOS_RAI o_T_Genm_Bandeja, XElement xEleArchivo)
        {
            return new T_GEND_ENVIOS_RAI_DA().prd_registrar_mensaje_rai(o_T_Genm_Bandeja, xEleArchivo);
        }
        public Dictionary<string, object> prd_update_mensaje_rai(T_GEND_ENVIOS_RAI o_T_Genm_Bandeja, XElement xEleArchivo)
        {
            return new T_GEND_ENVIOS_RAI_DA().prd_update_mensaje_rai(o_T_Genm_Bandeja, xEleArchivo);
        }
        public bool prd_recepcion_rai(string Index)
        {
            return new T_GEND_ENVIOS_RAI_DA().prd_recepcion_rai(Index);
        }
        public int prd_get_envio_rai(string Id_Notificacion)
        {
            return new T_GEND_ENVIOS_RAI_DA().prd_get_envio_rai(Id_Notificacion);
        }
        public bool prd_recepcion_plan_rai(string Index)
        {
            return new T_GEND_ENVIOS_RAI_DA().prd_recepcion_plan_rai(Index);
        }
        public string prd_get_email_rai(int Id_Notificacion_Rai, int Id_CT)
        {
            return new T_GEND_ENVIOS_RAI_DA().prd_get_email_rai(Id_Notificacion_Rai, Id_CT);
        }
        public string prd_get_email_psa_rai(int Id_Usuario)
        {
            return new T_GEND_ENVIOS_RAI_DA().prd_get_email_psa_rai(Id_Usuario);
        }
        public string prd_get_correo_respuesta_rai(int Id_Notificacion)
        {
            return new T_GEND_ENVIOS_RAI_DA().prd_get_correo_respuesta_rai(Id_Notificacion);
        }
    }
}
