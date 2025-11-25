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
    public class T_GEND_DETALLE_INFRACCION_LN
    {
        public List<T_GENM_INFRACCION> prd_sel_pag_Det_Infra(string In_Id_TipoInfractor, string In_Id_Infractor, string In_Id_Categoria, string flg_aprobado, string str_fec_ini, string str_fec_fin, string str_num_doc_tramite, string str_num_doc_expe, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GEND_DETALLE_INFRACCION_DA().prd_sel_pag_Det_Infra(In_Id_TipoInfractor, In_Id_Infractor, In_Id_Categoria, flg_aprobado, str_fec_ini, str_fec_fin, str_num_doc_tramite, str_num_doc_expe, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_accion(T_GEND_DETALLE_INFRACCION objDetaleInfraccion)
        {
            return new T_GEND_DETALLE_INFRACCION_DA().prd_inserta_accion(objDetaleInfraccion);
        }
        public List<T_GEND_DETALLE_INFRACCION> prd_ruta_expediente(string xid_infraccion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GEND_DETALLE_INFRACCION_DA().prd_ruta_expediente(xid_infraccion, NumPag, CantRegxPag);
        }
        public T_GEND_DETALLE_INFRACCION prd_det_paso_Infraccion(T_GEND_DETALLE_INFRACCION o_GEND_DETALLE_INFRACCION)
        {
            return new T_GEND_DETALLE_INFRACCION_DA().prd_det_paso_Infraccion(o_GEND_DETALLE_INFRACCION);
        }
        public Dictionary<string, object> prd_actualiza_accion(T_GEND_DETALLE_INFRACCION objDetaleInfraccion)
        {
            return new T_GEND_DETALLE_INFRACCION_DA().prd_actualiza_accion(objDetaleInfraccion);
        }
        public Dictionary<string, object> prd_elimina_accion(T_GEND_DETALLE_INFRACCION objDetaleInfraccion)
        {
            return new T_GEND_DETALLE_INFRACCION_DA().prd_elimina_accion(objDetaleInfraccion);
        }
        public Dictionary<string, object> prd_verifica_disposicion(string xid_detalle)
        {
            return new T_GEND_DETALLE_INFRACCION_DA().prd_verifica_disposicion(xid_detalle);
        }

        public Dictionary<string, object> prd_verifica_Cierre(string XID_UNIDAD_ACCION)
        {
            return new T_GEND_DETALLE_INFRACCION_DA().prd_verifica_Cierre(XID_UNIDAD_ACCION);
        }

        public T_GEND_DETALLE_INFRACCION prd_det_RutaInfraccion(T_GEND_DETALLE_INFRACCION o_GEND_DETALLE_INFRACCION)
        {
            return new T_GEND_DETALLE_INFRACCION_DA().prd_det_RutaInfraccion(o_GEND_DETALLE_INFRACCION);
        }

        public Dictionary<string, object> prd_det_SaveDatosComplementarios(T_GEND_DETALLE_INFRACCION objDetalleInfraccion)
        {
            return new T_GEND_DETALLE_INFRACCION_DA().prd_det_SaveDatosComplementarios(objDetalleInfraccion);
        }
        public Dictionary<string, object> prd_inserta_pasoMulti(T_GEND_DETALLE_INFRACCION objDetaleInfraccion, XElement xEleInfraccion)
        {
            return new T_GEND_DETALLE_INFRACCION_DA().prd_inserta_pasoMulti(objDetaleInfraccion, xEleInfraccion);
        }

        public Dictionary<string, object> prd_ValidaInformacion(T_GEND_DETALLE_INFRACCION objDetaleInfraccion, XElement xEleInfraccion)
        {
            return new T_GEND_DETALLE_INFRACCION_DA().prd_ValidaInformacion(objDetaleInfraccion, xEleInfraccion);
        }
    }
}
