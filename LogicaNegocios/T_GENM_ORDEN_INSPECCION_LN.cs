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
    public class T_GENM_ORDEN_INSPECCION_LN
    {
        public List<T_GENM_ORDEN_INSPECCION> prd_sel_pag_orden_inspeccion(T_GENM_ORDEN_INSPECCION o_OrdenInspeccion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_ORDEN_INSPECCION_DA().prd_sel_pag_orden_inspeccion(o_OrdenInspeccion, NumPag, CantRegxPag);
        } 
        public Dictionary<string, object> prd_actualiza_orden_inspeccion(T_GENM_ORDEN_INSPECCION o_OrdenInspeccion)
        {
            return new T_GENM_ORDEN_INSPECCION_DA().prd_actualiza_orden_inspeccion(o_OrdenInspeccion);
        }

        public Dictionary<string, object> prd_elimina_orden_inspeccion(int id_Orden_Inspeccion)
        {
            return new T_GENM_ORDEN_INSPECCION_DA().prd_elimina_orden_inspeccion(id_Orden_Inspeccion);
        }

        public Dictionary<string, object> prd_inserta_orden_inspeccion(T_GENM_ORDEN_INSPECCION o_OrdenInspeccion)
        {
            return new T_GENM_ORDEN_INSPECCION_DA().prd_inserta_orden_inspeccion(o_OrdenInspeccion);
        }

        public BEOrdenInspeccion prd_sel_parametros_orden_inspeccion()
        {
            return new T_GENM_ORDEN_INSPECCION_DA().prd_sel_parametros_orden_inspeccion();
        }

        public T_GENM_ORDEN_INSPECCION prd_sel_orden_inspeccion_xid(int id_Orden_Inspeccion)
        {
            return new T_GENM_ORDEN_INSPECCION_DA().prd_sel_orden_inspeccion_xid(id_Orden_Inspeccion);
        }

        public Dictionary<string, object> prd_sel_coordinacion_tecnica_inspector(int id_Inspeccion)
        {
            return new T_GENM_ORDEN_INSPECCION_DA().prd_sel_coordinacion_tecnica_inspector(id_Inspeccion);
        }

        public string prd_sel_coordinacion_tecnica_coordinador(int id_Coordinador)
        {
            return new T_GENM_ORDEN_INSPECCION_DA().prd_sel_coordinacion_tecnica_coordinador(id_Coordinador);
        }

        public Dictionary<string, object> prd_inserta_orden_inspeccion_xml(XElement o_OrdenInspeccion)
        {
            return new T_GENM_ORDEN_INSPECCION_DA().prd_inserta_orden_inspeccion_xml(o_OrdenInspeccion);
        }

    }
}
