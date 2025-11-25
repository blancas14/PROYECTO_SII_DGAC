using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_ADJUNTO_CERTIF_LN
    {
        public List<T_GENM_ADJUNTO_CERTIF> prd_select_adjuntos_expediente(string xid_respuesta_reunion, int  page, int pageSize)
        {
            return new T_GENM_ADJUNTO_CERTIF_DA().prd_select_adjuntosjpc(xid_respuesta_reunion, page,  pageSize);
        }
        public Dictionary<string, object> prd_inserta_documento(T_GENM_ADJUNTO_CERTIF o_GENM_ADJUNTO_CERTIF)
        {
            return new T_GENM_ADJUNTO_CERTIF_DA().prd_inserta_documento(o_GENM_ADJUNTO_CERTIF);
        }
        
        public T_GENM_ADJUNTO_CERTIF prd_detalle_documento(T_GENM_ADJUNTO_CERTIF o_Genm_Documento)
        {
            return new T_GENM_ADJUNTO_CERTIF_DA().prd_detalle_documento(o_Genm_Documento);
        }
        public Dictionary<string, object> prd_elimina_Adjunto(T_GENM_ADJUNTO_CERTIF objAdjunto)
        {
            return new T_GENM_ADJUNTO_CERTIF_DA().prd_elimina_Adjunto(objAdjunto);
        }
        public List<T_GENM_ADJUNTO_CERTIF> prd_view_adjuntos_expediente(string xid_certif_reunion, int page, int pageSize)
        {
            return new T_GENM_ADJUNTO_CERTIF_DA().prd_view_adjuntos_expediente(xid_certif_reunion, page, pageSize);
        }
        public T_GENM_ADJUNTO_CERTIF prd_det_respuesta(string xid_certif_reuniones)
        {
            return new T_GENM_ADJUNTO_CERTIF_DA().prd_det_respuesta(xid_certif_reuniones);
        }
    }
}
