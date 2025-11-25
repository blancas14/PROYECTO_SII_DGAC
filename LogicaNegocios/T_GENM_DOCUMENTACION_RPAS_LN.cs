using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_DOCUMENTACION_RPAS_LN
    {
        public List<T_GENM_DOCUMENTACION_RPAS> PRD_HSELEC_DOCUMENTACION(string XID_SOLICITUD_RPAS)
        {
            return new T_GEND_DOCUMENTACION_RPAS_DA().PRD_HSELEC_DOCUMENTACION(XID_SOLICITUD_RPAS);
        }

        public List<T_GENM_DOCUMENTACION_RPAS> PRD_PAGINA_DOCUMENTACION_RPAS(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_DOCUMENTACION_RPAS_DA().PRD_PAGINA_DOCUMENTACION_RPAS(descripcion, NumPag, CantRegxPag);
        }
        public T_GENM_DOCUMENTACION_RPAS PRD_DET_DOCUMENTACION_RPAS(T_GENM_DOCUMENTACION_RPAS OBJ)
        {
            return new T_GENM_DOCUMENTACION_RPAS_DA().PRD_DET_DOCUMENTACION_RPAS(OBJ);
        }
        public Dictionary<string, object> PRD_INSERTA_DOCUMENTACION_RPAS(T_GENM_DOCUMENTACION_RPAS OBJ)
        {
            return new T_GENM_DOCUMENTACION_RPAS_DA().PRD_INSERTA_DOCUMENTACION_RPAS(OBJ);
        }
        public Dictionary<string, object> PRD_ACTUALIZA_DOCUMENTACION_RPAS(T_GENM_DOCUMENTACION_RPAS OBJ)
        {
            return new T_GENM_DOCUMENTACION_RPAS_DA().PRD_ACTUALIZA_DOCUMENTACION_RPAS(OBJ);
        }
    }
}
