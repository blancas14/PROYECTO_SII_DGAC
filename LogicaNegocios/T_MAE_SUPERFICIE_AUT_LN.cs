using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_SUPERFICIE_AUT_LN
    {
        public List<T_MAE_SUPERFICIE_AUT> PRD_SEL_PAG_TIPO_SUPERF_AUT(string DESCRIPCION, int NumPag = 1, int CantRegxPag = 1)
        {
            return new T_MAE_SUPERFICIE_AUT_DA().PRD_SEL_PAG_TIPO_SUPERF_AUT(DESCRIPCION, NumPag, CantRegxPag);
        }
        public T_MAE_SUPERFICIE_AUT PRD_DET_SUPERFICIE_AUT(T_MAE_SUPERFICIE_AUT o_MAE_SUPERFICIE_AUT)
        {
            return new T_MAE_SUPERFICIE_AUT_DA().PRD_DET_SUPERFICIE_AUT(o_MAE_SUPERFICIE_AUT);
        }
        public Dictionary<string, object> PRD_INSERT_TIPO_SUPERF_AUT(T_MAE_SUPERFICIE_AUT o_TMAE_SUPERFICIE_AUT)
        {
            return new T_MAE_SUPERFICIE_AUT_DA().PRD_INSERT_TIPO_SUPERF_AUT(o_TMAE_SUPERFICIE_AUT);
        }
        public Dictionary<string, object> PRD_ACTUALIZA_TIPO_SUPERF_AUT(T_MAE_SUPERFICIE_AUT o_TMAE_SUPERFICIE_AUT)
        {
            return new T_MAE_SUPERFICIE_AUT_DA().PRD_ACTUALIZA_TIPO_SUPERF_AUT(o_TMAE_SUPERFICIE_AUT);
        }
    }
}
