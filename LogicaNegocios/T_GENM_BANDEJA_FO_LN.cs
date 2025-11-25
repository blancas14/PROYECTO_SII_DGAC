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
    public class T_GENM_BANDEJA_FO_LN
    {
        public List<T_GENM_BANDEJA_FO> prd_select_bandeja_fo(string Index)
        {
            return new T_GENM_BANDEJA_FO_DA().prd_select_bandeja_fo(Index);
        }
        public Dictionary<string, object> prd_inserta_mensaje_fo(T_GENM_BANDEJA_FO objBandeja, XElement xEleArchivo)
        {
            return new T_GENM_BANDEJA_FO_DA().prd_inserta_mensaje_fo(objBandeja, xEleArchivo);
        }
        public Dictionary<string, object> prd_update_plan_accion_ibis(T_GENM_BANDEJA_FO objBandeja)
        {
            return new T_GENM_BANDEJA_FO_DA().prd_update_plan_accion_ibis(objBandeja);
        }
        public bool prd_recepcion_plan_accion(string Index)
        {
            return new T_GENM_BANDEJA_FO_DA().prd_recepcion_plan_accion(Index);
        }
        public Dictionary<string, object> prd_registrar_mensaje_pa(T_GENM_BANDEJA_FO o_T_Genm_Bandeja, XElement xEleArchivo)
        {
            return new T_GENM_BANDEJA_FO_DA().prd_registrar_mensaje_pa(o_T_Genm_Bandeja, xEleArchivo);
        }
        public int prd_get_envio(string Id_Notificacion)
        {
            return new T_GENM_BANDEJA_FO_DA().prd_get_envio(Id_Notificacion);
        }
        public Dictionary<string, object> prd_inserta_grupo_aga_fo(T_GENM_BANDEJA_FO objBandeja, XElement xEleArchivo, XElement xEleSuceso)
        {
            return new T_GENM_BANDEJA_FO_DA().prd_inserta_grupo_aga_fo(objBandeja, xEleArchivo, xEleSuceso);
        }
        public Dictionary<string, object> prd_update_mensaje_pa(T_GENM_BANDEJA_FO o_T_Genm_Bandeja, XElement xEleArchivo)
        {
            return new T_GENM_BANDEJA_FO_DA().prd_update_mensaje_pa(o_T_Genm_Bandeja, xEleArchivo);
        }
        public string prd_get_email(int Id_Notificacion_Fo, int Id_CT)
        {
            return new T_GENM_BANDEJA_FO_DA().prd_get_email(Id_Notificacion_Fo, Id_CT);
        }
    }
}
