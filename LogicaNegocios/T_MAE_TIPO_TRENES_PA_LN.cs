using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_TRENES_PA_LN
    {
        public List<T_MAE_TIPO_TRENES_PA> prd_select_tipo_tren_pa()
        {
            return new T_MAE_TIPO_TRENES_PA_DA().prd_select_tipo_tren_pa();
        }
        public List<T_MAE_TIPO_TRENES_PA> prd_pagina_tipo_tren_pa(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_MAE_TIPO_TRENES_PA_DA().prd_pagina_tipo_tren_pa(Filtro, NumPag, CantRegxPag);
        }
        public T_MAE_TIPO_TRENES_PA prd_detalle_tipo_tren_pa(T_MAE_TIPO_TRENES_PA o_TMAE_TIPOTRENESPA)
        {
            return new T_MAE_TIPO_TRENES_PA_DA().prd_detalle_tipo_tren_pa(o_TMAE_TIPOTRENESPA);
        }
        public Dictionary<string, object> prd_inserta_tipo_tren_pa(T_MAE_TIPO_TRENES_PA o_TMAE_TIPOTRENESPA)
        {
            return new T_MAE_TIPO_TRENES_PA_DA().prd_inserta_tipo_tren_pa(o_TMAE_TIPOTRENESPA);
        }
        public Dictionary<string, object> prd_actualiza_tipo_tren_pa(T_MAE_TIPO_TRENES_PA o_TMAE_TIPOTRENESPA)
        {
            return new T_MAE_TIPO_TRENES_PA_DA().prd_actualiza_tipo_tren_pa(o_TMAE_TIPOTRENESPA);
        }
    }
}
