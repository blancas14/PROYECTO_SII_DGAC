using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_RESPONSABLE_SERVICIO_LN
    {
        public Dictionary<string, object> PRD_INSERTA_RESPONSABLE_SERVICIO(T_GENM_RESPONSABLE_SERVICIO o_TGENM_RESPONSABLE_SERVICIO)
        {
            return new T_GENM_RESPONSABLE_SERVICIO_DA().PRD_INSERTA_RESPONSABLE_SERVICIO(o_TGENM_RESPONSABLE_SERVICIO);
        }
        public List<T_GENM_RESPONSABLE_SERVICIO> PRD_SEL_PAG_RESPONSABLE(string Id_Servicio, string Str_Usuario, string Id_TipoAtención, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_RESPONSABLE_SERVICIO_DA().PRD_SEL_PAG_RESPONSABLE(Id_Servicio,Str_Usuario,Id_TipoAtención,NumPag,CantRegxPag);
        }

        public T_GENM_RESPONSABLE_SERVICIO PRD_MSELECT_RESPONSABLET(T_GENM_RESPONSABLE_SERVICIO o_GENM_RESPONSABLE_SERVICIO)
        {
            return new T_GENM_RESPONSABLE_SERVICIO_DA().PRD_MSELECT_RESPONSABLET(o_GENM_RESPONSABLE_SERVICIO);
        }
        public Dictionary<string, object> PRD_UPDATE_RESPONSABLE_SERVICIO(T_GENM_RESPONSABLE_SERVICIO o_TGENM_RESPONSABLE_SERVICIO)
        {
            return new T_GENM_RESPONSABLE_SERVICIO_DA().PRD_UPDATE_RESPONSABLE_SERVICIO(o_TGENM_RESPONSABLE_SERVICIO);
        }
        public Dictionary<string, object> PRD_DISABLED_RESPONSABLE_SERVICIO(T_GENM_RESPONSABLE_SERVICIO o_GENM_RESPONSABLE_SERVICIO)
        {
            return new T_GENM_RESPONSABLE_SERVICIO_DA().PRD_DISABLED_RESPONSABLE_SERVICIO(o_GENM_RESPONSABLE_SERVICIO);
        }

        public List<T_GENM_RESPONSABLE_SERVICIO> PRD_SEL_PAG_NOTIFICADOS(string XID_RECLAMO_SERVICIO)
        {
            return new T_GENM_RESPONSABLE_SERVICIO_DA().PRD_SEL_PAG_NOTIFICADOS(XID_RECLAMO_SERVICIO);
        }
    }
}
