using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ADJUNTO_INFRACCION_LN
    {
        public Dictionary<string, object> prd_inserta_documento(T_GEND_ADJUNTO_INFRACCION o_GEND_ADJUNTO_INFRACCION)
        {
            return new T_GEND_ADJUNTO_INFRACCION_DA().prd_inserta_documento(o_GEND_ADJUNTO_INFRACCION);
        }
        public List<T_GEND_ADJUNTO_INFRACCION> prd_select_adjuntos_expediente(string xid_detalle_infrac, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GEND_ADJUNTO_INFRACCION_DA().prd_select_adjuntos_expediente(xid_detalle_infrac, NumPag, CantRegxPag);
        }
        public T_GEND_ADJUNTO_INFRACCION prd_detalle_documento(T_GEND_ADJUNTO_INFRACCION o_Genm_Documento)
        {
            return new T_GEND_ADJUNTO_INFRACCION_DA().prd_detalle_documento(o_Genm_Documento);
        }
    }
}
