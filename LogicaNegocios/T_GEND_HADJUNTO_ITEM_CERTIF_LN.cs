using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_HADJUNTO_ITEM_CERTIF_LN
    {
        public List<T_GEND_HADJUNTO_ITEM_CERTIF> prd_select_adjuntos_expediente(string xid_hdesignacion_respuesta, int page, int pageSize)
        {
            return new T_GEND_HADJUNTO_ITEM_CERTIF_DA().prd_select_adjuntosjpc(xid_hdesignacion_respuesta, page, pageSize);
        }
        public Dictionary<string, object> prd_inserta_documento(T_GEND_HADJUNTO_ITEM_CERTIF o_GENM_ADJUNTO_CERTIF)
        {
            return new T_GEND_HADJUNTO_ITEM_CERTIF_DA().prd_inserta_documento(o_GENM_ADJUNTO_CERTIF);
        }
        public T_GEND_HADJUNTO_ITEM_CERTIF prd_detalle_documento(T_GEND_HADJUNTO_ITEM_CERTIF o_Genm_Documento)
        {
            return new T_GEND_HADJUNTO_ITEM_CERTIF_DA().prd_detalle_documento(o_Genm_Documento);
        }
        public Dictionary<string, object> prd_elimina_HAdjunto(T_GEND_HADJUNTO_ITEM_CERTIF objAdjunto)
        {
            return new T_GEND_HADJUNTO_ITEM_CERTIF_DA().prd_elimina_HAdjunto(objAdjunto);
        }
    }
}
