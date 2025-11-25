using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_VIA_LN
    {
        public List<T_MAE_TIPO_VIA> prd_pagina_tipo_via(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_MAE_TIPO_VIA_DA().prd_pagina_tipo_via(Filtro, NumPag, CantRegxPag);
        }
        public T_MAE_TIPO_VIA prd_detalle_tipo_via(T_MAE_TIPO_VIA o_TMAE_TIPOVIA)
        {
            return new T_MAE_TIPO_VIA_DA().prd_detalle_tipo_via(o_TMAE_TIPOVIA);
        }
        public Dictionary<string, object> prd_inserta_tipo_via(T_MAE_TIPO_VIA o_TMAE_TIPOVIA)
        {
            return new T_MAE_TIPO_VIA_DA().prd_inserta_tipo_via(o_TMAE_TIPOVIA);
        }
        public Dictionary<string, object> prd_actualiza_tipo_via(T_MAE_TIPO_VIA o_TMAE_TIPOVIA)
        {
            return new T_MAE_TIPO_VIA_DA().prd_actualiza_tipo_via(o_TMAE_TIPOVIA);
        }
    }
}
