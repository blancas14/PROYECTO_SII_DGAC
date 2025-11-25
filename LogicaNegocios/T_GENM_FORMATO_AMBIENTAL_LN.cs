using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_FORMATO_AMBIENTAL_LN
    {
        public Dictionary<string, object> prd_inserta_formato(T_GENM_FORMATO_AMBIENTAL o_Formato)
        {
            return new T_GENM_FORMATO_AMBIENTAL_DA().prd_inserta_formato(o_Formato);
        }
        public Dictionary<string, object> prd_actualiza_formato(T_GENM_FORMATO_AMBIENTAL o_Formato)
        {
            return new T_GENM_FORMATO_AMBIENTAL_DA().prd_actualiza_formato(o_Formato);
        }
        public List<T_GENM_FORMATO_AMBIENTAL> prd_pag_formato_ambiental(string CODIGO, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_FORMATO_AMBIENTAL_DA().prd_pag_formato_ambiental(CODIGO, NumPag, CantRegxPag);
        }
        public T_GENM_FORMATO_AMBIENTAL prd_detalle_formato(string Index)
        {
            return new T_GENM_FORMATO_AMBIENTAL_DA().prd_detalle_formato(Index);
        }
        public Dictionary<string, object> prd_inserta_rev_formato(T_GENM_FORMATO_AMBIENTAL o_Formato)
        {
            return new T_GENM_FORMATO_AMBIENTAL_DA().prd_inserta_rev_formato(o_Formato);
        }
    }
}
