using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_UNIDAD_MEDIDA_LN
    {
        public List<T_MAE_TIPO_UNIDAD_MEDIDA> prd_pagina_tip_uni_med(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_MAE_TIPO_UNIDAD_MEDIDA_DA().prd_pagina_tip_uni_med(Filtro, NumPag, CantRegxPag);
        }
        public List<T_MAE_TIPO_UNIDAD_MEDIDA> prd_select_tip_uni_med()
        {
            return new T_MAE_TIPO_UNIDAD_MEDIDA_DA().prd_select_tip_uni_med();
        }
        public T_MAE_TIPO_UNIDAD_MEDIDA prd_detalle_tip_uni_med(T_MAE_TIPO_UNIDAD_MEDIDA o_TMAE_TIPUNIDADMEDIDA)
        {
            return new T_MAE_TIPO_UNIDAD_MEDIDA_DA().prd_detalle_tip_uni_med(o_TMAE_TIPUNIDADMEDIDA);
        }
        public Dictionary<string, object> prd_inserta_tip_uni_med(T_MAE_TIPO_UNIDAD_MEDIDA o_TMAE_TIPUNIDADMEDIDA)
        {
            return new T_MAE_TIPO_UNIDAD_MEDIDA_DA().prd_inserta_tip_uni_med(o_TMAE_TIPUNIDADMEDIDA);
        }
        public Dictionary<string, object> prd_actualiza_tip_uni_med(T_MAE_TIPO_UNIDAD_MEDIDA o_TMAE_TIPUNIDADMEDIDA)
        {
            return new T_MAE_TIPO_UNIDAD_MEDIDA_DA().prd_actualiza_tip_uni_med(o_TMAE_TIPUNIDADMEDIDA);
        }

    }

}
