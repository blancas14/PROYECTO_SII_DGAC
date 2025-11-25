using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ESTADO_CARD_LN
    {
        public List<T_MAE_ESTADO_CARD> prd_sel_pag_estado_card(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_ESTADO_CARD_DA().prd_sel_pag_estado_card(descripcion, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_estado_card(T_MAE_ESTADO_CARD o_TMAE_ESTADO_CARD)
        {
            return new T_MAE_ESTADO_CARD_DA().prd_inserta_estado_card(o_TMAE_ESTADO_CARD);
        }
        public T_MAE_ESTADO_CARD prd_det_estado_card(T_MAE_ESTADO_CARD o_TMAE_ESTADO_CARD)
        {
            return new T_MAE_ESTADO_CARD_DA().prd_det_estado_card(o_TMAE_ESTADO_CARD);
        }
        public Dictionary<string, object> prd_actual_estado_card(T_MAE_ESTADO_CARD o_TMAE_ESTADO_CARD)
        {
            return new T_MAE_ESTADO_CARD_DA().prd_actual_estado_card(o_TMAE_ESTADO_CARD);
        }
        public List<T_MAE_ESTADO_CARD> prd_select_estado_card()
        {
            return new T_MAE_ESTADO_CARD_DA().prd_select_estado_card();
        }
    }
}