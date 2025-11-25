using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_OBSTRUCCION_AUT_LN
    {
        public List<T_MAE_OBSTRUCCION_AUT> PRD_SEL_PAG_TIPO_OBSTRUC_AUT(string DESCRIPCION, int NumPag = 1, int CantRegxPag = 1)
        {
            return new T_MAE_OBSTRUCCION_AUT_DA().PRD_SEL_PAG_TIPO_OBSTRUC_AUT(DESCRIPCION, NumPag, CantRegxPag);
        }
        public T_MAE_OBSTRUCCION_AUT PRD_DET_OBSTRUCCION_AUT(T_MAE_OBSTRUCCION_AUT o_MAE_SUPERFICIE_AUT)
        {
            return new T_MAE_OBSTRUCCION_AUT_DA().PRD_DET_OBSTRUCCION_AUT(o_MAE_SUPERFICIE_AUT);
        }
        public Dictionary<string, object> PRD_INSERT_TIPO_OBSTRUC_AUT(T_MAE_OBSTRUCCION_AUT o_TMAE_OBSTRUCCION_AUT)
        {
            return new T_MAE_OBSTRUCCION_AUT_DA().PRD_INSERT_TIPO_OBSTRUC_AUT(o_TMAE_OBSTRUCCION_AUT);
        }
        public Dictionary<string, object> PRD_ACTUALIZA_TIPO_OBSTRUC_AUT(T_MAE_OBSTRUCCION_AUT o_TMAE_OBSTRUCCION_AUT)
        {
            return new T_MAE_OBSTRUCCION_AUT_DA().PRD_ACTUALIZA_TIPO_OBSTRUC_AUT(o_TMAE_OBSTRUCCION_AUT);
        }
    
    }
}
