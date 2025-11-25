using AccesoDatos;
using Entidades;
using System.Collections.Generic;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GENM_PV_PREVALIDAR_OPSPECS_LN
    {
        public List<T_GENM_PV_PREVALIDAR_OPSPECS> Prd_Sel_Pag_Prevalidacion_Especificacion_Operacion_Pv(string descripcion, string xidPersonaJuridica, string xidUsuario, bool flgPerfilPrevalidacionAdmin, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PV_PREVALIDAR_OPSPECS_DA().Prd_Sel_Pag_Prevalidacion_Especificacion_Operacion_Pv(descripcion, xidPersonaJuridica, xidUsuario, flgPerfilPrevalidacionAdmin, NumPag, CantRegxPag);
        }
        public T_GENM_PV_PREVALIDAR_OPSPECS Prd_Det_Prevalidacion_Especificacion_Operacion_Pv(T_GENM_PV_PREVALIDAR_OPSPECS o_GENM_PV_PREVALIDAR_OPSPECS)
        {
            return new T_GENM_PV_PREVALIDAR_OPSPECS_DA().Prd_Det_Prevalidacion_Especificacion_Operacion_Pv(o_GENM_PV_PREVALIDAR_OPSPECS);
        }
        public Dictionary<string, object> Prd_Insert_Prevalidacion_Especificacion_Operacion_Pv(T_GENM_PV_PREVALIDAR_OPSPECS o_GENM_PV_PREVALIDAR_OPSPECS)
        {
            return new T_GENM_PV_PREVALIDAR_OPSPECS_DA().Prd_Insert_Prevalidacion_Especificacion_Operacion_Pv(o_GENM_PV_PREVALIDAR_OPSPECS);
        }
        public Dictionary<string, object> Prd_Update_Prevalidacion_Especificacion_Operacion_Pv(T_GENM_PV_PREVALIDAR_OPSPECS o_GENM_PV_PREVALIDAR_OPSPECS)
        {
            return new T_GENM_PV_PREVALIDAR_OPSPECS_DA().Prd_Update_Prevalidacion_Especificacion_Operacion_Pv(o_GENM_PV_PREVALIDAR_OPSPECS);
        }
        public List<T_GENM_PV_PREVALIDAR_OPSPECS> Prd_Trazabilidad_Especificacion_Operacion_Pv(BEPrevalidacionPV o_BEPrevalidacionPV, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PV_PREVALIDAR_OPSPECS_DA().Prd_Trazabilidad_Especificacion_Operacion_Pv(o_BEPrevalidacionPV, NumPag, CantRegxPag);
        }
    }
}
