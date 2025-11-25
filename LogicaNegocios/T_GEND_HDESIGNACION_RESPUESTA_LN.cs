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
    public class T_GEND_HDESIGNACION_RESPUESTA_LN
    {
        public Dictionary<string, object> prd_Inserta_EvaluacionItems (XElement xEleItem, string xid_designacion_reunion)
        {
            return new T_GEND_HDESIGNACION_RESPUESTA_DA().prd_Inserta_EvaluacionItems(xEleItem, xid_designacion_reunion);
        }
        public List<T_GEND_HDESIGNACION_RESPUESTA> prd_sel_pag_ItemRespuesta(string xid_designacion_reunion)
        {
            return new T_GEND_HDESIGNACION_RESPUESTA_DA().prd_sel_pag_ItemRespuesta(xid_designacion_reunion);
        }
        public T_GEND_HDESIGNACION_RESPUESTA prd_Cab_HDesignacion (string xid_designacion_reunion)
        {
            return new T_GEND_HDESIGNACION_RESPUESTA_DA().prd_Cab_HDesignacion(xid_designacion_reunion);
        }
        public List<T_GEND_HDESIGNACION_RESPUESTA> prd_sel_pag_HItemRespuesta(string xid_designacion_reunion, string xpaso)
        {
            return new T_GEND_HDESIGNACION_RESPUESTA_DA().prd_sel_pag_HItemRespuesta(xid_designacion_reunion, xpaso);
        }
        public T_GEND_HDESIGNACION_RESPUESTA prd_Cab_HDesignacionXReunion(string xid_certif_reuniones)
        {
            return new T_GEND_HDESIGNACION_RESPUESTA_DA().prd_Cab_HDesignacionXReunion(xid_certif_reuniones);
        }
        public List<T_GEND_HDESIGNACION_RESPUESTA> prd_sel_pag_HItemRespuesta2(string xid_certif_reuniones, string xpaso)
        {
            return new T_GEND_HDESIGNACION_RESPUESTA_DA().prd_sel_pag_HItemRespuesta2(xid_certif_reuniones, xpaso);
        }
        public T_GEND_HDESIGNACION_RESPUESTA prd_Get_IdDesignacionReunion(string xid_certif_reuniones)
        {
            return new T_GEND_HDESIGNACION_RESPUESTA_DA().prd_Get_IdDesignacionReunion(xid_certif_reuniones);
        }
    }
}
