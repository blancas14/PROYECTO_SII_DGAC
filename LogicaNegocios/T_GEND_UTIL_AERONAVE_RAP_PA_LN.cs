using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_UTIL_AERONAVE_RAP_PA_LN
    {
        public List<T_GEND_UTIL_AERONAVE_RAP_PA> prd_select_rap_pa()
        {
            return new T_GEND_UTIL_AERONAVE_RAP_PA_DA().prd_select_rap_pa();
        }
        public List<T_GEND_UTIL_AERONAVE_RAP_PA> prd_pagina_util_aer_rap_pa(string Filtro_Tipo_Rap, string Filtro_Rap, int NumPag, int CantRegxPag)
        {
            return new T_GEND_UTIL_AERONAVE_RAP_PA_DA().prd_pagina_util_aer_rap_pa(Filtro_Tipo_Rap, Filtro_Rap, NumPag, CantRegxPag);
        }
        public T_GEND_UTIL_AERONAVE_RAP_PA prd_detalle_util_aer_rap_pa(T_GEND_UTIL_AERONAVE_RAP_PA o_TGEND_UTILAERRAP)
        {
            return new T_GEND_UTIL_AERONAVE_RAP_PA_DA().prd_detalle_util_aer_rap_pa(o_TGEND_UTILAERRAP);
        }
        public Dictionary<string, object> prd_inserta_util_aer_rap_pa(T_GEND_UTIL_AERONAVE_RAP_PA o_TGEND_UTILAERRAP)
        {
            return new T_GEND_UTIL_AERONAVE_RAP_PA_DA().prd_inserta_util_aer_rap_pa(o_TGEND_UTILAERRAP);
        }
        public Dictionary<string, object> prd_actualiza_util_aer_rap_pa(T_GEND_UTIL_AERONAVE_RAP_PA o_TGEND_UTILAERRAP)
        {
            return new T_GEND_UTIL_AERONAVE_RAP_PA_DA().prd_actualiza_util_aer_rap_pa(o_TGEND_UTILAERRAP);
        }
        public List<T_GEND_UTIL_AERONAVE_RAP_PA> prd_select_rap_pa_i()
        {
            return new T_GEND_UTIL_AERONAVE_RAP_PA_DA().prd_select_rap_pa_i();
        }

    }
}
