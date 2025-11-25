using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_LEYENDA_PA_LN
    {
        public List<T_MAE_TIPO_LEYENDA_PA> prd_pagina_tipo_leyenda_pa(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_MAE_TIPO_LEYENDA_PA_DA().prd_pagina_tipo_leyenda_pa(Filtro, NumPag, CantRegxPag);
        }
        public T_MAE_TIPO_LEYENDA_PA prd_detalle_tipo_leyenda_pa(T_MAE_TIPO_LEYENDA_PA o_TMAE_TIPOLEYENDAPA)
        {
            return new T_MAE_TIPO_LEYENDA_PA_DA().prd_detalle_tipo_leyenda_pa(o_TMAE_TIPOLEYENDAPA);
        }
        public Dictionary<string, object> prd_inserta_tipo_leyenda_pa(T_MAE_TIPO_LEYENDA_PA o_TMAE_TIPOLEYENDAPA)
        {
            return new T_MAE_TIPO_LEYENDA_PA_DA().prd_inserta_tipo_leyenda_pa(o_TMAE_TIPOLEYENDAPA);
        }
        public Dictionary<string, object> prd_actualiza_tipo_leyenda_pa(T_MAE_TIPO_LEYENDA_PA o_TMAE_TIPOLEYENDAPA)
        {
            return new T_MAE_TIPO_LEYENDA_PA_DA().prd_actualiza_tipo_leyenda_pa(o_TMAE_TIPOLEYENDAPA);
        }
    }
}
