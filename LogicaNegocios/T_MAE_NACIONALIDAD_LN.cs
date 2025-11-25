using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_NACIONALIDAD_LN
    {
        public List<T_MAE_NACIONALIDAD> prd_sel_pag_nacionalidad(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_NACIONALIDAD_DA().prd_sel_pag_nacionalidad(descripcion, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_Nacionalidad(T_MAE_NACIONALIDAD o_TMAE_NACIONALIDAD)
        {
            return new T_MAE_NACIONALIDAD_DA().prd_inserta_Nacionalidad(o_TMAE_NACIONALIDAD);
        }
        public T_MAE_NACIONALIDAD prd_det_nacionalidad(T_MAE_NACIONALIDAD o_TMAE_NACIONALIDAD) 
        {
            return new T_MAE_NACIONALIDAD_DA().prd_det_nacionalidad(o_TMAE_NACIONALIDAD);
        }
        public Dictionary<string, object> prd_actual_nacionalidad(T_MAE_NACIONALIDAD o_TMAE_NACIONALIDAD)
        {
            return new T_MAE_NACIONALIDAD_DA().prd_actual_nacionalidad(o_TMAE_NACIONALIDAD);
        }
        public List<T_MAE_NACIONALIDAD> prd_select_Nacionalidad()
        {
            return new T_MAE_NACIONALIDAD_DA().prd_select_Nacionalidad();
        }

        public List<T_MAE_NACIONALIDAD> Prd_Obtener_Lista_Nacionalidad_WCF()
        {
            return new T_MAE_NACIONALIDAD_DA().Prd_Obtener_Lista_Nacionalidad_WCF();
        }
    }
}
