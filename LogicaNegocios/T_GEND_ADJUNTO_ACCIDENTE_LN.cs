using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ADJUNTO_ACCIDENTE_LN
    {
        public List<T_GEND_ADJUNTO_ACCIDENTE> prd_select_adjuntos_expediente(string xid_accidente_aereo, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GEND_ADJUNTO_ACCIDENTE_DA().prd_select_adjuntos_expediente(xid_accidente_aereo, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_documento(T_GEND_ADJUNTO_ACCIDENTE o_GEND_ADJUNTO_ACCIDENTE)
        {
            return new T_GEND_ADJUNTO_ACCIDENTE_DA().prd_inserta_documento(o_GEND_ADJUNTO_ACCIDENTE);
        }
        public T_GEND_ADJUNTO_ACCIDENTE prd_detalle_documento(T_GEND_ADJUNTO_ACCIDENTE o_Genm_Documento)
        {
            return new T_GEND_ADJUNTO_ACCIDENTE_DA().prd_detalle_documento(o_Genm_Documento);
        }
        public Dictionary<string, object> prd_elimina_Adjunto(T_GEND_ADJUNTO_ACCIDENTE objAdjunto)
        {
            return new T_GEND_ADJUNTO_ACCIDENTE_DA().prd_elimina_Adjunto(objAdjunto);
        }
    }
}
