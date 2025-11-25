using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_WWSS_SERVICE_LN
    {
        public List<T_MAE_WWSS_SERVICE> PRD_SEL_PAG_WWSS_SERVICE(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_WWSS_SERVICE_DA().PRD_SEL_PAG_WWSS_SERVICE(descripcion,NumPag,CantRegxPag);
        }

        public T_MAE_WWSS_SERVICE PRD_DET_WWSS_SERVICE(T_MAE_WWSS_SERVICE o_MAE_WWSS_SERVICE)
        {
            return new T_MAE_WWSS_SERVICE_DA().PRD_DET_WWSS_SERVICE(o_MAE_WWSS_SERVICE);
        }

        public Dictionary<string, object> PRD_INSERTA_WWSS_SERVICE(T_MAE_WWSS_SERVICE o_TMAE_WWSS_SERVICE)
        {
            return new T_MAE_WWSS_SERVICE_DA().PRD_INSERTA_WWSS_SERVICE(o_TMAE_WWSS_SERVICE);
        }

        public Dictionary<string, object> PRD_ACTUALIZA_WWSS_SERVICE(T_MAE_WWSS_SERVICE o_TMAE_WWSS_SERVICE)
        {
            return new T_MAE_WWSS_SERVICE_DA().PRD_ACTUALIZA_WWSS_SERVICE(o_TMAE_WWSS_SERVICE);
        }
    }
}
